using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Application.Extensions;
using StockManagementSystem.Application.Interfaces.Repositories;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Services;

public class AuditoriaService(
    IAuditRepository repository,
    IUnitOfWork unitOfWork) : IAuditoriaService
{
    public async Task RegistrarAsync(Guid? usuarioId, string entidade, string registroId, string resumo, TipoAcaoAuditoria acao, CancellationToken cancellationToken = default)
    {
        await repository.AddAsync(new AuditoriaSistema
        {
            UsuarioId = usuarioId,
            Entidade = entidade,
            RegistroId = registroId,
            ResumoAlteracao = resumo,
            Acao = acao,
            DataAcao = DateTime.UtcNow
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<AuditLogDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var query = repository.Query()
            .Include(x => x.Usuario)
            .Where(x => string.IsNullOrWhiteSpace(termo)
                        || x.Entidade.Contains(termo)
                        || x.ResumoAlteracao.Contains(termo)
                        || x.RegistroId.Contains(termo))
            .OrderByDescending(x => x.DataAcao)
            .Select(x => new AuditLogDto(x.Id, x.DataAcao, x.Usuario != null ? x.Usuario.NomeCompleto : "Sistema", x.Acao, x.Entidade, x.RegistroId, x.ResumoAlteracao));

        return await query.ToPagedResultAsync(pagina, tamanhoPagina, cancellationToken);
    }
}

public class DashboardService(
    IProdutoRepository produtoRepository,
    IRepository<ProdutoEstoque> estoqueRepository,
    IMovimentacaoRepository movimentacaoRepository,
    IParametroSistemaRepository parametroRepository) : IDashboardService
{
    public async Task<DashboardDto> GetAsync(DateTime? dataInicio, DateTime? dataFim, CancellationToken cancellationToken = default)
    {
        var inicio = dataInicio ?? DateTime.UtcNow.AddDays(-30);
        var fim = dataFim ?? DateTime.UtcNow;
        var parametros = await parametroRepository.ObterAtivoAsync(cancellationToken);

        var produtos = produtoRepository.Query()
            .Include(x => x.Categoria)
            .Include(x => x.Estoques);

        var movimentosPeriodo = movimentacaoRepository.Query()
            .Include(x => x.Produto)
            .Include(x => x.LocalizacaoDestino)
            .Where(x => x.DataMovimentacao >= inicio && x.DataMovimentacao <= fim);

        var totalProdutos = await produtos.CountAsync(cancellationToken);
        var totalProdutosAtivos = await produtos.CountAsync(x => x.Ativo, cancellationToken);
        var produtosAbaixoMinimo = await produtos.CountAsync(x => x.Estoques.Sum(stock => stock.QuantidadeAtual) <= x.QuantidadeMinima, cancellationToken);
        var produtosSemMovimentacaoRecente = await produtos.CountAsync(x => !x.Movimentacoes.Any(m => m.DataMovimentacao >= DateTime.UtcNow.AddDays(-parametros.DiasSemMovimentacaoParaAlerta)), cancellationToken);

        var entradasPeriodo = await movimentosPeriodo
            .Where(x => x.TipoMovimentacao == TipoMovimentacaoEstoque.Entrada || x.TipoMovimentacao == TipoMovimentacaoEstoque.Reposicao)
            .SumAsync(x => x.Quantidade, cancellationToken);

        var saidasPeriodo = await movimentosPeriodo
            .Where(x => x.TipoMovimentacao == TipoMovimentacaoEstoque.Saida || x.TipoMovimentacao == TipoMovimentacaoEstoque.Transferencia)
            .SumAsync(x => x.Quantidade, cancellationToken);

        var perdas = await movimentosPeriodo
            .Where(x => x.TipoMovimentacao == TipoMovimentacaoEstoque.Perda || x.TipoMovimentacao == TipoMovimentacaoEstoque.Avaria || x.TipoMovimentacao == TipoMovimentacaoEstoque.Vencimento)
            .SumAsync(x => x.Quantidade, cancellationToken);

        var ajustes = await movimentosPeriodo.CountAsync(x => x.TipoMovimentacao == TipoMovimentacaoEstoque.AjusteManual, cancellationToken);

        var maiorGiro = await movimentosPeriodo
            .GroupBy(x => x.Produto!.Nome)
            .Select(group => new KeyValuePair<string, decimal>(group.Key, group.Sum(x => x.Quantidade)))
            .OrderByDescending(x => x.Value)
            .Take(5)
            .ToListAsync(cancellationToken);

        var distribuicaoCategoria = await produtos
            .GroupBy(x => x.Categoria!.Nome)
            .Select(group => new KeyValuePair<string, int>(group.Key, group.Count()))
            .OrderByDescending(x => x.Value)
            .ToListAsync(cancellationToken);

        var distribuicaoLocalizacao = await estoqueRepository.Query()
            .Include(x => x.LocalizacaoEstoque)
            .GroupBy(x => x.LocalizacaoEstoque!.Nome)
            .Select(group => new KeyValuePair<string, int>(group.Key, group.Count()))
            .OrderByDescending(x => x.Value)
            .ToListAsync(cancellationToken);

        return new DashboardDto
        {
            TotalProdutos = totalProdutos,
            TotalProdutosAtivos = totalProdutosAtivos,
            ProdutosAbaixoMinimo = produtosAbaixoMinimo,
            ProdutosSemMovimentacaoRecente = produtosSemMovimentacaoRecente,
            EntradasPeriodo = entradasPeriodo,
            SaidasPeriodo = saidasPeriodo,
            VolumePerdasEAvarias = perdas,
            QuantidadeAjustes = ajustes,
            ProdutosMaiorGiro = maiorGiro,
            DistribuicaoPorCategoria = distribuicaoCategoria,
            DistribuicaoPorLocalizacao = distribuicaoLocalizacao
        };
    }
}

public class RelatorioService(
    IMovimentacaoRepository movimentacaoRepository,
    IProdutoRepository produtoRepository,
    IRepository<ProdutoEstoque> estoqueRepository) : IRelatorioService
{
    public async Task<ReportResultDto> GerarAsync(ReportFilterCommand command, CancellationToken cancellationToken = default)
    {
        var movimentoQuery = movimentacaoRepository.Query()
            .Include(x => x.Produto).ThenInclude(x => x!.Categoria)
            .Include(x => x.Produto).ThenInclude(x => x!.FornecedorPrincipal)
            .Include(x => x.UsuarioResponsavel)
            .Include(x => x.LocalizacaoOrigem)
            .Include(x => x.LocalizacaoDestino)
            .AsQueryable();

        if (command.DataInicio.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.DataMovimentacao >= command.DataInicio.Value);
        }

        if (command.DataFim.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.DataMovimentacao <= command.DataFim.Value);
        }

        if (command.ProdutoId.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.ProdutoId == command.ProdutoId.Value);
        }

        if (command.CategoriaId.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.Produto!.CategoriaId == command.CategoriaId.Value);
        }

        if (command.FornecedorId.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.Produto!.FornecedorPrincipalId == command.FornecedorId.Value);
        }

        if (command.TipoMovimentacao.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.TipoMovimentacao == command.TipoMovimentacao.Value);
        }

        if (command.LocalizacaoId.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.LocalizacaoOrigemId == command.LocalizacaoId.Value || x.LocalizacaoDestinoId == command.LocalizacaoId.Value);
        }

        if (command.UsuarioId.HasValue)
        {
            movimentoQuery = movimentoQuery.Where(x => x.UsuarioResponsavelId == command.UsuarioId.Value);
        }

        var movimentos = await movimentoQuery
            .OrderByDescending(x => x.DataMovimentacao)
            .Select(x => new ReportMovementDto(
                x.DataMovimentacao,
                x.Produto!.Nome,
                x.Produto.Categoria!.Nome,
                x.Produto.FornecedorPrincipal != null ? x.Produto.FornecedorPrincipal.NomeFantasia : null,
                x.TipoMovimentacao.ToString(),
                x.LocalizacaoOrigem != null ? x.LocalizacaoOrigem.Nome : null,
                x.LocalizacaoDestino != null ? x.LocalizacaoDestino.Nome : null,
                x.Quantidade,
                x.UsuarioResponsavel!.NomeCompleto,
                x.Motivo))
            .ToListAsync(cancellationToken);

        var estoqueCriticoQuery = estoqueRepository.Query()
            .Include(x => x.Produto)!.ThenInclude(x => x!.Categoria)
            .Include(x => x.LocalizacaoEstoque)
            .Where(x => x.Produto!.Ativo);

        if (command.ApenasEstoqueBaixo)
        {
            estoqueCriticoQuery = estoqueCriticoQuery.Where(x => x.QuantidadeAtual <= x.Produto!.QuantidadeMinima);
        }

        if (command.ApenasProdutosInativos)
        {
            estoqueCriticoQuery = estoqueCriticoQuery.Where(x => !x.Produto!.Ativo);
        }

        var estoqueCritico = await estoqueCriticoQuery
            .Select(x => new StockBalanceItemDto(
                x.ProdutoId,
                x.Produto!.Nome,
                x.Produto.CodigoInterno,
                x.Produto.Categoria!.Nome,
                x.LocalizacaoEstoque!.Nome,
                x.QuantidadeAtual,
                x.QuantidadeReservada,
                x.QuantidadeDisponivel,
                x.Produto.QuantidadeMinima,
                x.Produto.QuantidadeMaxima,
                x.UltimaMovimentacaoEm))
            .ToListAsync(cancellationToken);

        var produtosInativos = await produtoRepository.Query().CountAsync(x => !x.Ativo, cancellationToken);

        return new ReportResultDto
        {
            Movimentacoes = movimentos,
            EstoquesCriticos = estoqueCritico,
            ProdutosInativos = produtosInativos
        };
    }
}
