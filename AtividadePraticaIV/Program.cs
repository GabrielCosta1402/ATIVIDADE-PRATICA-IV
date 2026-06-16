using AtividadePraticaIV.Data;
using AtividadePraticaIV.Enums;
using AtividadePraticaIV.Models;
using AtividadePraticaIV.Repositories;
DatabaseCreator.CriarBancoETabelas();
var usuarioRepository = new UsuarioRepository();
var planoRepository = new PlanoRepository();
var conteudoRepository = new ConteudoRepository();
var assinaturaRepository = new AssinaturaRepository();
var pagamentoRepository = new PagamentoRepository();
while (true)
{
    Console.Clear();
    Console.WriteLine("===================================");
    Console.WriteLine("   SISTEMA DE STREAMING - CONSOLE  ");
    Console.WriteLine("===================================");
    Console.WriteLine("1 - Cadastrar usuário");
    Console.WriteLine("2 - Listar usuários");
    Console.WriteLine("3 - Listar planos");
    Console.WriteLine("4 - Cadastrar conteúdo");
    Console.WriteLine("5 - Listar conteúdos");
    Console.WriteLine("6 - Criar assinatura");
    Console.WriteLine("7 - Registrar pagamento mensal");
    Console.WriteLine("8 - Listar assinaturas");
    Console.WriteLine("9 - Listar pagamentos");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
    var opcao = Console.ReadLine();
    try
    {
        switch (opcao)
        {
            case "1":
                CadastrarUsuario();
                break;
            case "2":
                ListarUsuarios();
                break;
            case "3":
                ListarPlanos();
                break;
            case "4":
                CadastrarConteudo();
                break;
            case "5":
                ListarConteudos();
                break;
            case "6":
                CriarAssinatura();
                break;
            case "7":
                RegistrarPagamento();
                break;
            case "8":
                ListarAssinaturas();
                break;
            case "9":
                ListarPagamentos();
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Opção inválida.");
                Pausar();
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
        Pausar();
    }
}
void CadastrarUsuario()
{
    Console.Clear();
    Console.WriteLine("=== CADASTRAR USUÁRIO ===");
    Console.Write("Nome: ");
    var nome = Console.ReadLine() ?? "";
    Console.Write("E-mail: ");
    var email = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
    {
        Console.WriteLine("Nome e e-mail são obrigatórios.");
        Pausar();
        return;
    }
    var usuario = new Usuario
    {
        Nome = nome,
        Email = email
    };
    var id = usuarioRepository.Cadastrar(usuario);
    Console.WriteLine($"Usuário cadastrado com sucesso. ID gerado: {id}");
    Pausar();
}
void ListarUsuarios()
{
    Console.Clear();
    Console.WriteLine("=== USUÁRIOS CADASTRADOS ===");
    ListarUsuariosSemPausar();
    Pausar();
}
void ListarPlanos()
{
    Console.Clear();
    Console.WriteLine("=== PLANOS DISPONÍVEIS ===");
    ListarPlanosSemPausar();
    Pausar();
}
void CadastrarConteudo()
{
    Console.Clear();
    Console.WriteLine("=== CADASTRAR CONTEÚDO ===");
    Console.Write("Título: ");
    var titulo = Console.ReadLine() ?? "";
    Console.WriteLine("Tipo do conteúdo:");
    Console.WriteLine("1 - Filme");
    Console.WriteLine("2 - Série");
    var tipoOpcao = LerInteiro("Escolha: ");
    var tipo = tipoOpcao == 2 ? TipoConteudo.Serie : TipoConteudo.Filme;
    Console.Write("Classificação indicativa: ");
    var classificacao = Console.ReadLine() ?? "";
    Console.WriteLine();
    Console.WriteLine("Planos disponíveis:");
    ListarPlanosSemPausar();
    var planoMinimoId = LerInteiro("ID do plano mínimo para acessar esse conteúdo: ");
    if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(classificacao))
    {
        Console.WriteLine("Título e classificação são obrigatórios.");
        Pausar();
        return;
    }
    var planoExiste = planoRepository.BuscarPorId(planoMinimoId);
    if (planoExiste == null)
    {
        Console.WriteLine("Plano informado não existe.");
        Pausar();
        return;
    }
    var conteudo = new Conteudo
    {
        Titulo = titulo,
        Tipo = tipo,
        ClassificacaoIndicativa = classificacao,
        PlanoMinimoId = planoMinimoId
    };
    var id = conteudoRepository.Cadastrar(conteudo);
    Console.WriteLine($"Conteúdo cadastrado com sucesso. ID gerado: {id}");
    Pausar();
}
void ListarConteudos()
{
    Console.Clear();
    Console.WriteLine("=== CONTEÚDOS CADASTRADOS ===");
    var conteudos = conteudoRepository.Listar();
    if (conteudos.Count == 0)
    {
        Console.WriteLine("Nenhum conteúdo cadastrado.");
    }
    foreach (var conteudo in conteudos)
    {
        Console.WriteLine(conteudo.ObterResumo());
    }
    Pausar();
}
void CriarAssinatura()
{
    Console.Clear();
    Console.WriteLine("=== CRIAR ASSINATURA ===");
    Console.WriteLine("Usuários cadastrados:");
    ListarUsuariosSemPausar();
    var usuarioId = LerInteiro("ID do usuário: ");
    Console.WriteLine();
    Console.WriteLine("Planos disponíveis:");
    ListarPlanosSemPausar();
    var planoId = LerInteiro("ID do plano escolhido: ");
    var plano = planoRepository.BuscarPorId(planoId);
    if (plano == null)
    {
        Console.WriteLine("Plano informado não existe.");
        Pausar();
        return;
    }
    var diaVencimento = LerInteiro("Dia de vencimento mensal: ");
    if (diaVencimento < 1 || diaVencimento > 28)
    {
        Console.WriteLine("Use um dia de vencimento entre 1 e 28.");
        Pausar();
        return;
    }
    var id = assinaturaRepository.Criar(usuarioId, planoId, diaVencimento);
    Console.WriteLine($"Assinatura criada com sucesso. ID gerado: {id}");
    Console.WriteLine($"Plano escolhido: {plano.Nome} - R$ {plano.PrecoMensal:F2} por mês.");
    Pausar();
}
void RegistrarPagamento()
{
    Console.Clear();
    Console.WriteLine("=== REGISTRAR PAGAMENTO MENSAL ===");
    Console.WriteLine("Assinaturas cadastradas:");
    ListarAssinaturasSemPausar();
    var assinaturaId = LerInteiro("ID da assinatura: ");
    Console.WriteLine("Método de pagamento:");
    Console.WriteLine("1 - Cartão");
    Console.WriteLine("2 - Pix");
    var metodoOpcao = LerInteiro("Escolha: ");
    var metodo = metodoOpcao == 2 ? MetodoPagamento.Pix : MetodoPagamento.Cartao;
    Console.Write("Mês de referência, exemplo 2026-06: ");
    var mesReferencia = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(mesReferencia))
    {
        Console.WriteLine("O mês de referência é obrigatório.");
        Pausar();
        return;
    }
    var id = pagamentoRepository.Registrar(assinaturaId, metodo, mesReferencia);
    Console.WriteLine($"Pagamento registrado com sucesso. ID gerado: {id}");
    Pausar();
}
void ListarAssinaturas()
{
    Console.Clear();
    Console.WriteLine("=== ASSINATURAS CADASTRADAS ===");
    ListarAssinaturasSemPausar();
    Pausar();
}
void ListarPagamentos()
{
    Console.Clear();
    Console.WriteLine("=== PAGAMENTOS REGISTRADOS ===");
    var pagamentos = pagamentoRepository.Listar();
    if (pagamentos.Count == 0)
    {
        Console.WriteLine("Nenhum pagamento registrado.");
    }
    foreach (var pagamento in pagamentos)
    {
        Console.WriteLine(pagamento);
    }
    Pausar();
}
void ListarUsuariosSemPausar()
{
    var usuarios = usuarioRepository.Listar();
    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nenhum usuário cadastrado.");
    }
    foreach (var usuario in usuarios)
    {
        Console.WriteLine(usuario.ObterResumo());
    }
}
void ListarPlanosSemPausar()
{
    var planos = planoRepository.Listar();
    if (planos.Count == 0)
    {
        Console.WriteLine("Nenhum plano cadastrado.");
    }
    foreach (var plano in planos)
    {
        Console.WriteLine(plano.ObterResumo());
        Console.WriteLine($"Acesso: {plano.AcessoConteudos}");
    }
}
void ListarAssinaturasSemPausar()
{
    var assinaturas = assinaturaRepository.Listar();
    if (assinaturas.Count == 0)
    {
        Console.WriteLine("Nenhuma assinatura cadastrada.");
    }
    foreach (var assinatura in assinaturas)
    {
        Console.WriteLine(assinatura);
    }
}
int LerInteiro(string mensagem)
{
    Console.Write(mensagem);

    int valor;

    while (!int.TryParse(Console.ReadLine(), out valor))
    {
        Console.Write("Valor inválido. Digite novamente: ");
    }

    return valor;
}
void Pausar()
{
    Console.WriteLine();
    Console.WriteLine("Pressione ENTER para continuar...");
    Console.ReadLine();
}