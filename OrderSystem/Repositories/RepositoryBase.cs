using OrderSystem.Context;

namespace OrderSystem.Repositories;

public abstract class RepositoryBase
{
    protected AppDatabaseContext _context;

    protected RepositoryBase(AppDatabaseContext context)
    {
        _context = context;
    }
}