namespace EcoCiclo.Api.Services;

// Convertidas em resposta HTTP pelo TratadorDeExcecoes

/// <summary>404: registro nao existe.</summary>
public class NaoEncontradoException(string mensagem) : Exception(mensagem);

/// <summary>422: pedido valido, mas a regra de negocio nao permite.</summary>
public class RegraNegocioException(string mensagem) : Exception(mensagem);

/// <summary>403: autenticado, mas sem permissao para este registro.</summary>
public class AcessoNegadoException(string mensagem) : Exception(mensagem);

/// <summary>401: usuario ou senha invalidos.</summary>
public class CredenciaisInvalidasException() : Exception("Usuario ou senha invalidos");
