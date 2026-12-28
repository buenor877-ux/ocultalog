"""Testes gerados pelo Hypothesis: ele inventa milhares de entradas e procura as que escapam."""

from hypothesis import given, settings
from hypothesis import strategies as st

from ocultalog.cartao import cartao_valido
from ocultalog.cpf import calcular_digito
from ocultalog.nucleo import ocultar

# texto em volta do dado, sem letras nem números, que poderiam mudar o que o dado é
EM_VOLTA = st.text(alphabet=" \t\n.,;!?()'\"<>-_:|#", max_size=10)
EXECUCOES = settings(max_examples=500, deadline=None)


def com_digito_de_luhn(numeros: str) -> str:
    """Completa os 15 primeiros números de um cartão com o dígito verificador."""
    for digito in "0123456789":
        if cartao_valido(numeros + digito):
            return numeros + digito
    raise AssertionError("todo número tem um dígito de Luhn")


@EXECUCOES
@given(
    nove=st.from_regex(r"[0-9]{9}", fullmatch=True),
    formato=st.sampled_from(["{0}.{1}.{2}-{3}", "{0}{1}{2}{3}", "{0} {1} {2} {3}"]),
    antes=EM_VOLTA,
    depois=EM_VOLTA,
)
def test_cpf_valido_nunca_aparece(nove, formato, antes, depois):
    primeiro = calcular_digito(nove, 10)
    segundo = calcular_digito(f"{nove}{primeiro}", 11)
    cpf = formato.format(nove[:3], nove[3:6], nove[6:], f"{primeiro}{segundo}")
    saida = ocultar(f"{antes} {cpf} {depois}")
    assert cpf not in saida


@EXECUCOES
@given(
    meio=st.from_regex(r"[0-9]{14}", fullmatch=True),
    separador=st.sampled_from(["", " ", "-"]),
    antes=EM_VOLTA,
    depois=EM_VOLTA,
)
def test_cartao_valido_nunca_aparece(meio, separador, antes, depois):
    numeros = com_digito_de_luhn("4" + meio)
    cartao = separador.join(numeros[i : i + 4] for i in range(0, 16, 4))
    assert cartao not in ocultar(f"{antes} {cartao} {depois}")


@EXECUCOES
@given(
    campo=st.sampled_from(["senha", "token", "api_key", "password"]),
    valor=st.from_regex(r"[A-Za-z0-9@#$%&*!]{6,30}", fullmatch=True),
)
def test_segredo_de_campo_nunca_aparece(campo, valor):
    assert ocultar(f"{campo}={valor}") == f"{campo}=[OCULTO]"


@EXECUCOES
@given(texto=st.text(max_size=300))
def test_qualquer_texto_nao_quebra_e_ocultar_de_novo_nao_muda(texto):
    uma_vez = ocultar(texto)
    assert ocultar(uma_vez) == uma_vez


# pedaços que aparecem em logs: o acaso puro quase nunca monta um campo ou um dado
PEDACOS = (
    "nome",
    "senha",
    ":",
    "=",
    " ",
    "'",
    '"',
    "{",
    "}",
    "[",
    "]",
    "(",
    ")",
    ",",
    ";",
    "|",
    "\\",
    "\n",
    "@",
    ".",
    "-",
    "/",
    "cnpj",
    "tel",
    "Bearer",
    "eyJ",
    "Maria",
    "1",
    "4111",
    "99999-0000",
    "[OCULTO]",
    "a@exemplo.com",
)


@EXECUCOES
@given(pedacos=st.lists(st.sampled_from(PEDACOS), max_size=30))
def test_pedacos_de_log_nao_quebram_e_nao_vazam_o_cpf(pedacos):
    texto = "".join(pedacos)
    saida = ocultar(f"{texto} 123.456.789-09")
    assert "123.456.789-09" not in saida
