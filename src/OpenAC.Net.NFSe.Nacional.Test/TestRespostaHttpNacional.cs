using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Schema;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using OpenAC.Net.DFe.Core.Collection;
using OpenAC.Net.DFe.Core.Common;
using OpenAC.Net.DFe.Core.Http;
using OpenAC.Net.NFSe.Nacional.Common;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using OpenAC.Net.NFSe.Nacional.Webservice;
using OpenAC.Net.NFSe.Nacional.Webservice.Nacional;

namespace OpenAC.Net.NFSe.Nacional.Test;

/// <summary>
/// Testes offline do provedor Nacional com um transporte HTTP falso: não exigem <c>.env</c>,
/// certificado real nem acesso ao Sefin Nacional.
/// </summary>
public class TestRespostaHttpNacional
{
    private const string CnpjPrestador = "12345678000195";
    private const string CodMunicipio = "3550308";
    private const string UrlHomologacao = "https://sefin.producaorestrita.nfse.test/SefinNacional";
    private const string ChaveNFSe = "35503082212345678000195000000000000726010000000001";

    private const string RetornoRejeicao =
        """{"tipoAmbiente":2,"versaoAplicativo":"1.0","dataHoraProcessamento":"2026-01-01T10:00:00-03:00","erros":[{"codigo":"E0310","descricao":"Código de tributação inválido"}]}""";

    [Test]
    [Arguments(HttpStatusCode.BadRequest)]
    [Arguments(HttpStatusCode.UnprocessableEntity)]
    [Arguments(HttpStatusCode.InternalServerError)]
    [Arguments(HttpStatusCode.BadGateway)]
    [Arguments(HttpStatusCode.ServiceUnavailable)]
    public async Task EnviarDps_RespostaDeErro_ExpoeStatusHttp(HttpStatusCode status)
    {
        var (provedor, _, _) = CriarProvedor(status, RetornoRejeicao);

        var resposta = await provedor.EnviarAsync(MontarDps());

        await Assert.That(resposta.Sucesso).IsFalse();
        await Assert.That(resposta.StatusHttp).IsEqualTo(status);
        await Assert.That(resposta.JsonRetorno).IsEqualTo(RetornoRejeicao);
    }

    [Test]
    public async Task EnviarDps_FalhaSemCorpoJson_AindaExpoeStatusHttp()
    {
        var (provedor, _, _) = CriarProvedor(HttpStatusCode.BadGateway, "<html><body>502 Bad Gateway</body></html>");

        var resposta = await provedor.EnviarAsync(MontarDps());

        await Assert.That(resposta.Sucesso).IsFalse();
        await Assert.That(resposta.Resultado).IsNull();
        await Assert.That(resposta.StatusHttp).IsEqualTo(HttpStatusCode.BadGateway);
    }

    [Test]
    public async Task EnviarDps_Sucesso_ExpoeStatusHttp()
    {
        var (provedor, _, _) = CriarProvedor(HttpStatusCode.Created,
            """{"tipoAmbiente":2,"chaveAcesso":"35503082212345678000195000000000000726010000000001"}""");

        var resposta = await provedor.EnviarAsync(MontarDps());

        await Assert.That(resposta.Sucesso).IsTrue();
        await Assert.That(resposta.StatusHttp).IsEqualTo(HttpStatusCode.Created);
    }

    [Test]
    public async Task ConsultaChaveDps_NaoEncontrada_ExpoeStatusHttp()
    {
        var (provedor, transporte, _) = CriarProvedor(HttpStatusCode.NotFound, """{"erro":{"codigo":"E2220","descricao":"DPS não encontrada"}}""");

        var resposta = await provedor.ConsultaChaveDpsAsync("DPS355030821234567800019500001000000000000007");

        await Assert.That(transporte.UltimaUrl).IsEqualTo($"{UrlHomologacao}/dps/DPS355030821234567800019500001000000000000007");
        await Assert.That(resposta.Sucesso).IsFalse();
        await Assert.That(resposta.StatusHttp).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    [Arguments(DFeTipoAmbiente.Homologacao, "https://sefin.producaorestrita.nfse.gov.br/SefinNacional")]
    [Arguments(DFeTipoAmbiente.Producao, "https://sefin.nfse.gov.br/sefinnacional")]
    public async Task ConsultarNFSe_PorChaveNaSefin_RetornaNotaDoXmlCompactado(DFeTipoAmbiente ambiente, string urlBase)
    {
        var xml = $"""<NFSe xmlns="http://www.sped.fazenda.gov.br/nfse" versao="1.01"><infNFSe Id="NFS{ChaveNFSe}"><nNFSe>7</nNFSe></infNFSe></NFSe>""";
        using var dados = new MemoryStream();
        using (var gzip = new GZipStream(dados, CompressionMode.Compress, leaveOpen: true))
            gzip.Write(Encoding.UTF8.GetBytes(xml));
        var retorno = JsonSerializer.Serialize(new { chaveAcesso = ChaveNFSe, nfseXmlGZipB64 = Convert.ToBase64String(dados.ToArray()) });
        var (provedor, transporte) = CriarProvedorParaConsulta(HttpStatusCode.OK, retorno, ambiente);

        var resposta = await provedor.ConsultarNFSeAsync(new ConsultaNFSeFiltro { ChaveNFSe = ChaveNFSe });

        await Assert.That(transporte.UltimaUrl).IsEqualTo($"{urlBase}/nfse/{ChaveNFSe}");
        await Assert.That(resposta.Sucesso).IsTrue();
        await Assert.That(resposta.XmlRetorno).IsEqualTo(xml);
        var nota = resposta.Resultado!.NotasFiscais.Single();
        await Assert.That(nota.Informacoes.Id).IsEqualTo($"NFS{ChaveNFSe}");
        await Assert.That(nota.Informacoes.NumeroNFSe).IsEqualTo(7L);
    }

    [Test]
    [Arguments(HttpStatusCode.NotFound)]
    [Arguments(HttpStatusCode.Forbidden)]
    [Arguments(HttpStatusCode.OK)]
    public async Task ConsultarNFSe_SemXml_PreservaStatusSemConfirmarEmissao(HttpStatusCode status)
    {
        var (provedor, _) = CriarProvedorParaConsulta(status, "{}", DFeTipoAmbiente.Homologacao);

        var resposta = await provedor.ConsultarNFSeAsync(new ConsultaNFSeFiltro { ChaveNFSe = ChaveNFSe });

        await Assert.That(resposta.Sucesso).IsFalse();
        await Assert.That(resposta.StatusHttp).IsEqualTo(status);
        await Assert.That(resposta.Resultado!.NotasFiscais.Count).IsEqualTo(0);
    }

    [Test]
    public async Task NFSeResponse_CriadaSemStatus_MantemStatusHttpNulo()
    {
        var json = NFSeResponse<RespostaEnvioDps>.Create("", "", "{}", false);
        var xml = NFSeResponse<RespostaEnvioDps>.Create("", "", false, new RespostaEnvioDps());

        await Assert.That(json.StatusHttp).IsNull();
        await Assert.That(xml.StatusHttp).IsNull();
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task EnviarDps_NaoEscreveNoConsole(bool assinarXml)
    {
        var (provedor, _, _) = CriarProvedor(HttpStatusCode.BadRequest, RetornoRejeicao, assinarXml);
        var dps = MontarDps();
        if (!assinarXml)
        {
            // Com AssinarXml desligado o chamador entrega a DPS já assinada.
            var (_, _, configuracao) = CriarProvedor(HttpStatusCode.OK, "{}");
            dps.Assinar(configuracao);
        }

        await provedor.EnviarAsync(dps);

        await Assert.That(TestContext.Current!.Output.GetStandardOutput()).IsEmpty();
    }

    [Test]
    [Arguments(10)]
    [Arguments(12)]
    public async Task EnviarDps101_EmProducao_ValidaComSchemaDoCaminhoConfigurado(int dia)
    {
        var (provedor, transporte, configuracao) = CriarProvedor(HttpStatusCode.Created, "{}");
        configuracao.WebServices.Ambiente = DFeTipoAmbiente.Producao;
        var dps = MontarDps();
        dps.Informacoes.TipoAmbiente = DFeTipoAmbiente.Producao;
        dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 12, dia, 12, 0, 0, TimeSpan.FromHours(-3));
        dps.Informacoes.Competencia = dps.Informacoes.DhEmissao.Date;

        var schemas = Path.Combine(AppContext.BaseDirectory, "Schemas", "1.01");
        configuracao.Arquivos.PathSchemas = Path.Combine(schemas, "Homologacao");
        await Assert.That(async () => { await provedor.EnviarAsync(dps); })
            .Throws<XmlSchemaValidationException>();

        configuracao.Arquivos.PathSchemas = Path.Combine(schemas, "Producao");
        var resposta = await provedor.EnviarAsync(dps);

        await Assert.That(resposta.Sucesso).IsTrue();
        await Assert.That(dps.Xml.Contains("<indDest>0</indDest>", StringComparison.Ordinal)).IsFalse();
        await Assert.That(transporte.UltimaUrl).IsEqualTo("https://sefin.nfse.test/SefinNacional/nfse");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Release2_ConsultaServicosMunicipais_RetornaServicosTipados(bool listaNaRaiz)
    {
        const string lista = """[{"cTribNac":"010101","cTribMun":"003"},{"cTribNac":"010102"}]""";
        var retorno = listaNaRaiz ? lista : "{\"servicos\":" + lista + "}";
        var (provedor, transporte, _) = CriarProvedor(HttpStatusCode.OK, retorno);

        var resposta = await provedor.ConsultarServicosMunicipaisAsync(3550308, new DateTime(2026, 11, 24));
        var servicos = resposta.Resultado!.Servicos;

        await Assert.That(transporte.UltimaUrl).IsEqualTo("https://adn.nfse.test/parametrizacao/3550308/2026-11-24/servicos");
        await Assert.That(resposta.Sucesso).IsTrue();
        await Assert.That(resposta.StatusHttp).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(resposta.JsonRetorno).IsEqualTo(retorno);
        await Assert.That(servicos[0].CodigoTributacaoNacional).IsEqualTo("010101");
        await Assert.That(servicos[0].CodigoTributacaoMunicipal).IsEqualTo("003");
        await Assert.That(servicos[1].CodigoTributacaoMunicipal).IsNull();
    }

    [Test]
    public async Task Release2_ConsultaServicosMunicipais_PreservaErrosDoServico()
    {
        var (provedor, _, _) = CriarProvedor(HttpStatusCode.BadRequest, RetornoRejeicao);

        var resposta = await provedor.ConsultarServicosMunicipaisAsync(3550308, new DateTime(2026, 11, 24));

        await Assert.That(resposta.Sucesso).IsFalse();
        await Assert.That(resposta.StatusHttp).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(resposta.Resultado!.Erros.Single().Codigo).IsEqualTo("E0310");
    }

    [Test]
    [Arguments(DFeTipoAmbiente.Producao, "https://sefin.nfse.gov.br/v2")]
    [Arguments(DFeTipoAmbiente.Homologacao, "https://sefin.producaorestrita.nfse.gov.br/SefinNacional")]
    public async Task Nacional102_EnviaDpsAssinadaNoEnderecoOficial(DFeTipoAmbiente ambiente, string urlBase)
    {
        var (_, _, configuracao) = CriarProvedor(HttpStatusCode.Created, "{}");
        configuracao.Geral.Versao = VersaoNFSe.Ve102;
        configuracao.WebServices.CodigoMunicipio = -1;
        configuracao.WebServices.Ambiente = ambiente;
        configuracao.Arquivos.PathSchemas = Path.Combine(AppContext.BaseDirectory, "Schemas", "1.02");
        var transporte = new TransporteFalso(HttpStatusCode.Created, "{}");
        var provedor = NFSeServiceManager.Instance.GetProvider(configuracao, transporte, certificateLoader: () => null);
        var dps = MontarDps();
        dps.Versao = VersaoNFSe.Ve102;
        dps.Informacoes.TipoAmbiente = ambiente;
        dps.Informacoes.DhEmissao = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.FromHours(-3));
        dps.Informacoes.Competencia = dps.Informacoes.DhEmissao.Date;
        dps.Informacoes.Servico.Informacoes.CodNBS = "115012000";
        dps.Informacoes.IBSCBS = new RTCInfoIBSCBS { CodigoIndicadorOperacao = "100301" };
        dps.Informacoes.IBSCBS.Valores.Tributos.CodigoSituacaoTributaria = "000";
        dps.Informacoes.IBSCBS.Valores.Tributos.CodigoClassificacaoTributaria = "000001";

        var resposta = await provedor.EnviarAsync(dps);

        await Assert.That(resposta.Sucesso).IsTrue();
        await Assert.That(transporte.UltimaUrl).IsEqualTo($"{urlBase}/nfse");
        await Assert.That(dps.Xml).Contains("versao=\"1.02\"");
        await Assert.That(dps.Xml).Contains("<indDest>0</indDest>");
        await Assert.That(dps.Xml).Contains("<trib><CST>000</CST><cClassTrib>000001</cClassTrib></trib>");
    }

    [Test]
    public async Task Nacional102_ConsultaChaveAlfanumericaESoUsaLegadoSeNaoEncontrar()
    {
        var configuracao = new ConfiguracaoNFSe();
        configuracao.Geral.Versao = VersaoNFSe.Ve102;
        configuracao.WebServices.CodigoMunicipio = -1;
        configuracao.WebServices.Ambiente = DFeTipoAmbiente.Producao;
        var transporte = new TransporteFalso(HttpStatusCode.NotFound, "{}");
        var provedor = NFSeServiceManager.Instance.GetProvider(configuracao, transporte, certificateLoader: () => null);
        var chave = ChaveNFSe[..45] + "A1B2" + ChaveNFSe[^1];

        await provedor.ConsultarNFSeAsync(new ConsultaNFSeFiltro { ChaveNFSe = chave });

        await Assert.That(transporte.Urls[0]).IsEqualTo($"https://sefin.nfse.gov.br/v2/nfse/{chave}");
        await Assert.That(transporte.Urls[1]).IsEqualTo($"https://sefin.nfse.gov.br/sefinnacional/nfse/{chave}");
    }

    [Test]
    [Arguments(VersaoNFSe.Ve101, "https://sefin.nfse.gov.br/sefinnacional")]
    [Arguments(VersaoNFSe.Ve102, "https://sefin.nfse.gov.br/v2")]
    public async Task Nacional102_EnviaCancelamentoParaVersaoDoDocumento(VersaoNFSe versao, string urlBase)
    {
        var (_, _, configuracao) = CriarProvedor(HttpStatusCode.BadRequest, "{}");
        configuracao.Geral.Versao = VersaoNFSe.Ve102;
        configuracao.WebServices.CodigoMunicipio = -1;
        configuracao.WebServices.Ambiente = DFeTipoAmbiente.Producao;
        configuracao.Arquivos.PathSchemas = Path.Combine(AppContext.BaseDirectory, "Schemas", "1.02");
        var transporte = new TransporteFalso(HttpStatusCode.BadRequest, "{}");
        var provedor = NFSeServiceManager.Instance.GetProvider(configuracao, transporte, certificateLoader: () => null);
        var chave = versao == VersaoNFSe.Ve102 ? ChaveNFSe[..45] + "A1B2" + ChaveNFSe[^1] : ChaveNFSe;
        var evento = new PedidoRegistroEvento
        {
            Versao = versao,
            Informacoes = new InfPedReg
            {
                Id = $"PRE{chave}{TipoEventoCod.Cancelamento}",
                TipoAmbiente = DFeTipoAmbiente.Producao,
                DhEvento = DateTimeOffset.Now,
                CNPJAutor = CnpjPrestador,
                ChNFSe = chave,
                Evento = new EventoCancelamento { CodMotivo = MotivoCancelamento.ErroEmissao, Motivo = "Cancelamento de teste" }
            }
        };

        await provedor.EnviarEventoAsync(evento);

        await Assert.That(transporte.UltimaUrl).IsEqualTo($"{urlBase}/nfse/{chave}/eventos");
    }

    private static (NacionalWebservice provedor, TransporteFalso transporte, ConfiguracaoNFSe configuracao) CriarProvedor(HttpStatusCode status,
        string corpo, bool assinarXml = true)
    {
        using var rsa = RSA.Create(2048);
        var requisicao = new CertificateRequest($"CN=PRESTADOR DE TESTE:{CnpjPrestador}", rsa,
            HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificado = requisicao.CreateSelfSigned(DateTimeOffset.Now.AddDays(-1), DateTimeOffset.Now.AddDays(1));

        var configuracao = new ConfiguracaoNFSe();
        configuracao.Geral.Versao = VersaoNFSe.Ve101;
        configuracao.Geral.Salvar = false;
        configuracao.Geral.AssinarXml = assinarXml;
        configuracao.Arquivos.Salvar = false;
        configuracao.Arquivos.PathSchemas = Path.Combine(AppContext.BaseDirectory, "Schemas", "1.01", "Homologacao");
        configuracao.Certificados.CertificadoBytes = certificado.Export(X509ContentType.Pfx, "1234");
        configuracao.Certificados.Senha = "1234";
        configuracao.WebServices.Ambiente = DFeTipoAmbiente.Homologacao;

        var servico = new NFSeServiceInfo
        {
            Codigo = int.Parse(CodMunicipio),
            Provider = NFSeProvider.Nacional,
            Nome = "São Paulo",
            UF = DFeSiglaUF.SP,
            Ambientes = new DFeCollection<NFSeEnvironment>
            {
                new NFSeEnvironment
                {
                    Ambiente = DFeTipoAmbiente.Homologacao,
                    Enderecos = new Dictionary<TipoUrl, string>
                    {
                        { TipoUrl.Enviar, UrlHomologacao },
                        { TipoUrl.ConsultarChaveDps, UrlHomologacao },
                        { TipoUrl.ParametrosMunicipais, "https://adn.nfse.test/parametrizacao" }
                    }
                },
                new NFSeEnvironment
                {
                    Ambiente = DFeTipoAmbiente.Producao,
                    Enderecos = new Dictionary<TipoUrl, string>
                    {
                        { TipoUrl.Enviar, "https://sefin.nfse.test/SefinNacional" }
                    }
                }
            }
        };

        var transporte = new TransporteFalso(status, corpo);
        return (new NacionalWebservice(configuracao, servico, transporte), transporte, configuracao);
    }

    private static (NFSeWebserviceBase provedor, TransporteFalso transporte) CriarProvedorParaConsulta(
        HttpStatusCode status, string corpo, DFeTipoAmbiente ambiente)
    {
        var configuracao = new ConfiguracaoNFSe();
        configuracao.WebServices.CodigoMunicipio = -1;
        configuracao.WebServices.Ambiente = ambiente;
        var transporte = new TransporteFalso(status, corpo);
        var provedor = NFSeServiceManager.Instance.GetProvider(configuracao, transporte, certificateLoader: () => null);
        return (provedor, transporte);
    }

    private static Dps MontarDps()
    {
        var dps = new Dps
        {
            Versao = VersaoNFSe.Ve101,
            Informacoes = new InfDps
            {
                TipoAmbiente = DFeTipoAmbiente.Homologacao,
                DhEmissao = DateTimeOffset.Now,
                LocalidadeEmitente = CodMunicipio,
                Serie = "00001",
                NumeroDps = "7",
                Competencia = DateTime.Today,
                TipoEmitente = EmitenteDps.Prestador,
                Prestador = new PrestadorDps
                {
                    CNPJ = CnpjPrestador,
                    Email = "prestador@teste.com",
                    Regime = new RegimeTributario
                    {
                        OptanteSimplesNacional = OptanteSimplesNacional.NaoOptante,
                        RegimeEspecial = RegimeEspecial.Nenhum
                    }
                },
                Tomador = new InfoPessoaNFSe
                {
                    CNPJ = "98765432000198",
                    Nome = "Tomador de Teste Ltda",
                    Endereco = new EnderecoNFSe
                    {
                        Logradouro = "Avenida Paulista",
                        Numero = "1000",
                        Bairro = "Bela Vista",
                        Municipio = new MunicipioNacional { CodMunicipio = CodMunicipio, CEP = "01310100" }
                    }
                },
                Servico = new ServicoNFSe
                {
                    Localidade = new LocalidadeNFSe { CodMunicipioPrestacao = CodMunicipio },
                    Informacoes = new InformacoesServico
                    {
                        CodTributacaoNacional = "010101",
                        Descricao = "Servico de desenvolvimento de software"
                    }
                },
                Valores = new ValoresDps
                {
                    ValoresServico = new ValoresServico { Valor = 100 },
                    Tributos = new TributosNFSe
                    {
                        Municipal = new TributoMunicipal
                        {
                            ISSQN = TributoISSQN.OperacaoTributavel,
                            TipoRetencaoISSQN = TipoRetencaoISSQN.NaoRetido
                        },
                        Total = new TotalTributos
                        {
                            PorcentagemTotal = new PorcentagemTotalTributos
                            {
                                TotalEstadual = 0,
                                TotalFederal = 0,
                                TotalMunicipal = 0
                            }
                        }
                    }
                }
            }
        };
        dps.GerarId();
        return dps;
    }

    /// <summary>Responde toda requisição com o status e o corpo informados.</summary>
    private sealed class TransporteFalso(HttpStatusCode status, string corpo) : IDFeHttpTransport
    {
        public string? UltimaUrl { get; private set; }
        public List<string?> Urls { get; } = [];

        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, DFeHttpTransportOptions options,
            CancellationToken cancellationToken = default)
        {
            UltimaUrl = request.RequestUri?.ToString();
            Urls.Add(UltimaUrl);
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(corpo) });
        }
    }
}
