namespace Matrimony.DataLayer;

public sealed class DbContextRegistry
{
    private readonly List<Type> _contextTypes = [];

    public IReadOnlyList<Type> ContextTypes => _contextTypes;

    public void Register(Type contextType)
    {
        if (!_contextTypes.Contains(contextType))
        {
            _contextTypes.Add(contextType);
        }
    }
}
