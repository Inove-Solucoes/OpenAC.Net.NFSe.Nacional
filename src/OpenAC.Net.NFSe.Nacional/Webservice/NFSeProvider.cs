using System.ComponentModel;

namespace OpenAC.Net.NFSe.Nacional.Webservice;

/// <summary>
/// Enumeração dos provedores de NFSe suportados.
/// </summary>
public enum NFSeProvider : sbyte
{
    /// <summary>
    /// Nenhum provedor selecionado.
    /// </summary>
    Nacional = -1,

    /// <summary>
    /// Provedor Abaco.
    /// </summary>
    Abaco = 0,

    /// <summary>
    /// Provedor Betha.
    /// </summary>
    Betha = 1,

    /// <summary>
    /// Provedor Coplan.
    /// </summary>
    Coplan = 3,

    /// <summary>
    /// Provedor ISS DSF.
    /// </summary>
    ISSDSF = 4,

    /// <summary>
    /// Provedor Ginfes.
    /// </summary>
    Ginfes = 5,

    /// <summary>
    /// Provedor NFe Cidades.
    /// </summary>
    [Description("NFe Cidades")]
    NFeCidades = 6,

    /// <summary>
    /// Provedor ISSRio.
    /// </summary>
    [Description("Nota Carioca")]
    ISSRio = 7,

    /// <summary>
    /// Provedor BHISS.
    /// </summary>
    BHISS = 8,

    /// <summary>
    /// Provedor ISSSaoPaulo.
    /// </summary>
    [Description("São Paulo")]
    ISSSaoPaulo = 9,

    /// <summary>
    /// Provedor WebIss.
    /// </summary>
    WebIss = 10,

    /// <summary>
    /// Provedor FissLex.
    /// </summary>
    FissLex = 12,

    /// <summary>
    /// Provedor ISSVitoria.
    /// </summary>
    [Description("Vitoria")]
    ISSVitoria = 13,

    /// <summary>
    /// Provedor SmarAPD.
    /// </summary>
    SmarAPD = 14,

    /// <summary>
    /// Provedor Equiplano.
    /// </summary>
    Equiplano = 15,

    /// <summary>
    /// Provedor Fiorilli.
    /// </summary>
    Fiorilli = 16,

    /// <summary>
    /// Provedor Pronim.
    /// </summary>
    Pronim = 17,

    /// <summary>
    /// Provedor ISSNet.
    /// </summary>
    ISSNet = 18,

    /// <summary>
    /// Provedor DBSeller.
    /// </summary>
    DBSeller = 19,

    /// <summary>
    /// Provedor SigISS.
    /// </summary>
    SigISS = 20,

    /// <summary>
    /// Provedor Conam.
    /// </summary>
    Conam = 21,

    /// <summary>
    /// Provedor ISS Goiânia.
    /// </summary>
    [Description("Goiania")]
    ISSGoiania = 22,

    /// <summary>
    /// Provedor ISSe.
    /// </summary>
    ISSe = 23,

    /// <summary>
    /// Provedor SimplISS.
    /// </summary>
    SimplISS = 24,

    /// <summary>
    /// Provedor SpeedGov.
    /// </summary>
    SpeedGov = 25,

    /// <summary>
    /// Provedor ISS Curitiba.
    /// </summary>
    ISSCuritiba = 26,

    /// <summary>
    /// Provedor SystemPro.
    /// </summary>
    SystemPro = 27,

    /// <summary>
    /// Provedor Citta.
    /// </summary>
    Citta = 28,

    /// <summary>
    /// Provedor SigISS Web.
    /// </summary>
    SigISSWeb = 30,

    /// <summary>
    /// Provedor RLZ Informática.
    /// </summary>
    [Description("RLZ Informática")]
    RLZ = 31,

    /// <summary>
    /// Provedor IISPortoVelho.
    /// </summary>
    [Description("Porto Velho")]
    IISPortoVelho = 32,

    /// <summary>
    /// Provedor Assessor Público.
    /// </summary>
    AssessorPublico = 33,

    /// <summary>
    /// Provedor Mitra.
    /// </summary>
    Mitra = 34,

    /// <summary>
    /// Provedor SiapNet.
    /// </summary>
    SiapNet = 35,

    /// <summary>
    /// Provedor IPM.
    /// </summary>
    IPM = 36,

    /// <summary>
    /// Provedor Sintese.
    /// </summary>
    Sintese = 37,

    /// <summary>
    /// Provedor DSF.
    /// </summary>
    DSF = 38,

    /// <summary>
    /// Provedor ABase.
    /// </summary>
    ABase = 39,

    /// <summary>
    /// Provedor MetropolisWeb.
    /// </summary>
    [Description("Metro Web")]
    MetropolisWeb = 40,

    /// <summary>
    /// Provedor Thema.
    /// </summary>
    Thema = 41,

    /// <summary>
    /// Provedor Fisco.
    /// </summary>
    Fisco = 42,

    /// <summary>
    /// Provedor ISSSJP.
    /// </summary>
    ISSSJP = 43,

    /// <summary>
    /// Provedor Sigep.
    /// </summary>
    Sigep = 45,

    /// <summary>
    /// Provedor Tiplan.
    /// </summary>
    Tiplan = 46,

    /// <summary>
    /// Provedor ISS Integra - Nobe Sistemas.
    /// </summary>
    [Description("ISS Integra - Nobe Sistemas")]
    ISSIntegra = 47,

    /// <summary>
    /// Provedor ISSRecife.
    /// </summary>
    ISSRecife = 48,

    /// <summary>
    /// Provedor Agili.
    /// </summary>
    Agili = 49,

    /// <summary>
    /// Provedor Megasoft.
    /// </summary>
    Megasoft = 50,

    /// <summary>
    /// Provedor FintelISS.
    /// </summary>
    FintelISS = 51,

    /// <summary>
    /// Provedor GIAP.
    /// </summary>
    GIAP = 53,

    /// <summary>
    /// Provedor GISS.
    /// </summary>
    GISS = 52,

    /// <summary>
    /// ISS govbr.cloud
    /// </summary>
    [Description("ISS govbr.cloud")]
    GovBR = 54,

    /// <summary>
    /// Identificador legado de Vila Velha, atendido pelo provedor SIL Tecnologia.
    /// </summary>
    [Description("Vila Velha SOAP")]
    VilaVelhaSoap = 55,

    /// <summary>
    /// Domingos Martins
    /// </summary>
    [Description("Domingos Martins")]
    DomingosMartins = 56,

    /// <summary>
    /// Marilândia
    /// </summary>
    [Description("Marilândia")]
    Marilandia = 57,

    /// <summary>
    /// Mantenópolis
    /// </summary>
    [Description("Mantenópolis")]
    Mantenopolis = 58,

    /// <summary>
    /// Rio Novo do Sul
    /// </summary>
    [Description("Rio Novo do Sul")]
    RioNovoDoSul = 59,

    /// <summary>
    /// Boa Esperança
    /// </summary>
    [Description("Boa Esperança")]
    BoaEsperanca = 60,

    /// <summary>
    /// Afonso Claudio
    /// </summary>
    [Description("Afonso Claudio")]
    AfonsoClaudio = 61,

    /// <summary>
    /// Água Doce do Norte
    /// </summary>
    [Description("Água Doce do Norte")]
    AguaDoceDoNorte = 62,

    /// <summary>
    /// Alegre
    /// </summary>
    [Description("Alegre")]
    Alegre = 63,

    /// <summary>
    /// Alto Rio Novo
    /// </summary>
    [Description("Alto Rio Novo")]
    AltoRioNovo = 64,

    /// <summary>
    /// Apiacá
    /// </summary>
    [Description("Apiacá")]
    Apiaca = 65,

    /// <summary>
    /// Dores do Rio Preto
    /// </summary>
    [Description("Dores do Rio Preto")]
    DoresDoRioPreto = 66,

    /// <summary>
    /// Ecoporanga
    /// </summary>
    [Description("Ecoporanga")]
    Ecoporanga = 67,

    /// <summary>
    /// Fundão
    /// </summary>
    [Description("Fundão")]
    Fundao = 68,

    /// <summary>
    /// Guaçuí
    /// </summary>
    [Description("Guaçuí")]
    Guacui = 69,

    /// <summary>
    /// Ibiraçu
    /// </summary>
    [Description("Ibiraçu")]
    Ibiracu = 70,

    /// <summary>
    /// Ibitirama
    /// </summary>
    [Description("Ibitirama")]
    Ibitirama = 71,

    /// <summary>
    /// Itaguaçu
    /// </summary>
    [Description("Itaguaçu")]
    Itaguacu = 72,

    /// <summary>
    /// Itapemirim
    /// </summary>
    [Description("Itapemirim")]
    Itapemirim = 73,

    /// <summary>
    /// Itarana
    /// </summary>
    [Description("Itarana")]
    Itarana = 74,

    /// <summary>
    /// Jerônimo Monteiro
    /// </summary>
    [Description("Jerônimo Monteiro")]
    JeronimoMonteiro = 75,

    /// <summary>
    /// João Neiva
    /// </summary>
    [Description("João Neiva")]
    JoaoNeiva = 76,

    /// <summary>
    /// Marataizes
    /// </summary>
    [Description("Marataizes")]
    Marataizes = 77,

    /// <summary>
    /// Marechal Floriano
    /// </summary>
    [Description("Marechal Floriano")]
    MarechalFloriano = 78,

    /// <summary>
    /// Mimoso do Sul
    /// </summary>
    [Description("Mimoso do Sul")]
    MimosoDoSul = 79,

    /// <summary>
    /// Nova Venécia
    /// </summary>
    [Description("Nova Venécia")]
    NovaVenecia = 80,

    /// <summary>
    /// Pancas
    /// </summary>
    [Description("Pancas")]
    Pancas = 81,

    /// <summary>
    /// Piúma
    /// </summary>
    [Description("Piúma")]
    Piuma = 82,

    /// <summary>
    /// Provedor SIL Tecnologia (webservice NotaFiscalNacional, layout nacional).
    /// </summary>
    [Description("SIL Tecnologia")]
    SilTecnologia = 83
}
