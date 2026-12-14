using cfg;
using Cysharp.Threading.Tasks;

public interface IConfigService
{
    Tables Tables { get; }
    UniTask LoadAllConfigsAsync();
}
