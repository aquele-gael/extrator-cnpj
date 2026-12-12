# Receita extrator

Tem o papel de criar uma base clonada dos dados públicos
disponibilizados pela [receita federal](https://www.gov.br/receitafederal/pt-br/assuntos/orientacao-tributaria/cadastros/consultas/dados-publicos-cnpj).

O processo automatizado é executado uma vez por mês e consiste no download e processamento dos arquivos, em seguida upload para o Amazon S3 onde uma trigger é disparada para cada arquivo enviado, assim executando uma Lambda Function que faz a importação dos dados para o banco. Atualmente somente o backend para PostgreSQL está implementado.

As configurações versionadas são modelos sem credenciais. Forneça a conexão PostgreSQL e as configurações de geocodificação por configuração local ou variáveis de ambiente: postgresql.connectionString, geocode.apiKey, geocode.baseUrl e geocode.solution. Não versione valores reais. Arquivos appsettings.Development.json e appsettings.Production.json são ignorados pelo Git.

A integração de geocodificação exige um serviço compatível com o contrato em WebServices. Adapte o contrato ao provedor escolhido, incluindo o campo Solucao; o endereço e os identificadores do serviço original foram removidos.

As aplicações que podem ser executadas e suas funções são as abaixo:

## Scraper

Faz o download dos arquivos de acordo com os links disponibilizados na [página da receita](https://www.gov.br/receitafederal/pt-br/assuntos/orientacao-tributaria/cadastros/consultas/dados-publicos-cnpj), em seguida extrai os arquivos ZIP. O conteúdo desses arquivos é texto plano no formato CSV. Porém, no momento da escrita desse readme (19/07/2022) os dados dentro do arquivo apresentam vários problemas de formatação, duplicidade e
até caracteres inválidos. Para isso, é feito o tratamento do conteúdo e cada arquivo é quebrado em várias partes menores para que possa ser processado mais efetivamente pela Function.

Os arquivos são divididos em partes de 56MB em um formato preparado para ser usado como insert pela aplicação de importação. A nomenclatura dos arquivos segue o padrão ENTIDADE NUM.PARTE, ex.: Empresa 1.5 (Dados do tipo Empresa, arquivo 1 de 10, parte 5 de ?). Os dados maiores são dividos em 10 arquivos já pela receita federal, enquanto dados menores são disponibilizados em apenas um arquivo.

Feita a extração e separação em chunks dos arquivos, eles são opcionalmente enviados para a Amazon S3 (não é feito o envio caso queira fazer o processamento local via o ImporterConsole), onde são processados pela Lambda.

## ImporterConsole

É a implementação da lógica de importação dos chunks individuais porém em sequência e buscando do armazenamento local da máquina, para fins de teste e consulta do banco de dados.

Existe o controle de quais arquivos já foram processados, assim caso haja a necessidade de pausar o processo ou ocorra algum erro ao longo da execução, possa resumir de onde foi consumido por último.

Devido a quantidade de dados, não é feita validação dos dados em si ou da formatação, confiando assim que os arquivos foram gerados utilizando versões compatíveis do Scraper e ImporterConsole.

## ImporterLambda

Implementação da mesma aplicação acima usando o Amazon SDK para execução em ambiente Lambda. A diferença entre as duas é que a Function vai ter várias instâncias executando em paralelo processando arquivos diferentes, e tem o papel de processar uma única chunk dividida e enviada pelo Scraper.

## API

Implementação de uma API de consulta utilizando GraphQL. Existem diversos endpoints onde podem ser consultados os dados seja por paginação (passando offset e limit da janela desejada), ou por chave (ex.: CNPJ ou Codigo, dependendo do dado).

Para os dados paginados, o endpoint é o nome da entidade/dado no plural (ex.: Empresas, NaturezasJuridicas), enquanto a consulta por chave é feita com o sufixo GetByCodigo ou GetByCnpj (ex.: EmpresaGetByCnpj).

Os dados do tipo Estabelecimento tem como chave não apenas o CnpjBasico, mas também a Ordem e o Digito verificador, assim a consulta pode ser feita apenas pelo básico (retornando todas as filiais da empresa), ou pelo CNPJ completo que retorna apenas um dado. O formato do CNPJ completo deve ser de apenas digitos, 14 no total.

Já os dados do tipo Socio podem ser consultados por paginação ou por CNPJ básico da empresa, e ambos os endpoints retornam listas de mais de um resultado.

Para os demais dados, é respeitada a nomenclatura e funcionamento mais acima de paginação e pesquisa por chave.

Quando uma pesquisa que tem retorno em lista não retorna nenhum dado, é retornado pelo GraphQL uma lista vazia. E ao pesquisar por chave (apenas um resultado) com um valor não existente, um resultado null é retornado.