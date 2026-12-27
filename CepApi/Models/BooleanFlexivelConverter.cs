using System.Text.Json;
using System.Text.Json.Serialization;

namespace CepApi.Models;

/// <summary>
/// Lê um booleano que pode vir como booleano JSON (true/false) ou como string ("true"/"false").
/// O ViaCEP retorna "erro": "true" (string) para um CEP com formato válido mas inexistente,
/// e esse formato quebraria a desserialização de um bool comum.
/// </summary>
public sealed class BooleanFlexivelConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.True:
                return true;
            case JsonTokenType.False:
                return false;
            case JsonTokenType.String:
                return bool.TryParse(reader.GetString(), out var valor) && valor;
            case JsonTokenType.Number:
                return reader.TryGetInt64(out var numero) && numero != 0;
            default:
                return false;
        }
    }

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        => writer.WriteBooleanValue(value);
}
