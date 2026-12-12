using Application;

using Domain;

using Logging;

using Microsoft.Extensions.Configuration;

using Repository.PostgreSQL;
using Repository.PostgreSQL.Entity;

var config = ConfigurationHelper.BuildConfigFile();
var repository = new BaseRepository(config);

while (true)
{
    try
    {
        var version = repository.GetDatabaseVersion();
        Console.WriteLine($"\nVersão atual do banco: {version}");

        var updatePending = version != BaseRepository.GetLatestDatabaseVersion() ? "(pendente)" : "";

        var opts = @$"
Selecione uma opção:
0 - Sair
1 - Executar scripts de atualização do banco {updatePending}
2 - Realizar importação dos dados para o banco
3 - Atualizar geolocation dos estabelecimentos no banco buscando na API de endereços
4 - Verificar mudanças de endereço entre estabelecimento e a tabela endereço
5 - Resetar campo de 'buscado geolocation' no banco para buscar novamente na API
6 - Consultar API Keys
7 - Criar nova API Key
> ";
        Console.Write(opts);
        int opt = -1;
        if (int.TryParse(Console.ReadLine(), out int t))
        {
            opt = t;
        }

        if (opt < 0 || opt > 6)
        {
            Console.WriteLine("Opção não reconhecida");
            continue;
        }
        else if (opt == 0)
        {
            break;
        }

        Console.Write("Continuar? S/N\n>");
        if (Console.ReadLine() != "S")
        {
            continue;
        }

        switch (opt)
        {
            case 1:
                repository.PerformUpgrade();
                break;
            case 2:
                FullDataImporter.Import();
                break;
            case 3:
                CriarGeosetting(config).Update();
                break;
            case 4:
                CriarGeosetting(config).VerificarAlteracoesEndereco();
                break;
            case 5:
                CriarGeosetting(config).ResetarConsultado();
                break;
            case 6:
                PrintApiKeys(config);
                break;
            case 7:
                Console.Write("Nome da chave:");
                new ApiKeyRepository(config).SaveNewKey(Console.ReadLine() ?? "");
                PrintApiKeys(config);
                break;
            default:
                break;
        }
    }
    catch (Exception e)
    {
        Console.WriteLine($"{e.Message}\n{e.StackTrace}");
        break;
    }
}

static void PrintApiKeys(IConfiguration config)
{
    Console.WriteLine("ApiKeys:");
    foreach (var key in new ApiKeyRepository(config).GetAll())
    {
        Console.WriteLine($"\t* {key.Nome} - {key.Chave}");
    }
}

static GeoSetting CriarGeosetting(IConfiguration config)
{
    Console.WriteLine("UF ou Codigo Municipio (Vazio para buscar todos): ");

    var ret = Console.ReadLine();
    string? uf = null, mun = null;

    if (!string.IsNullOrEmpty(ret))
    {
        if (ret.Length == 2 && ret.All(c => char.IsLetter(c)))
        {
            uf = ret;
        }
        else if (ret.All(c => char.IsDigit(c)))
        {
            mun = ret;
        } else
        {
            Console.WriteLine("UF ou codigo não entendido. Continuando com valor vazio.");
        }
    }

    return new GeoSetting(config, uf, mun);
}
