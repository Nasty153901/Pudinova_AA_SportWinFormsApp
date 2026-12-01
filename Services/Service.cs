using System;
using System.Collections.Generic;
using System.Text;
using SportWinFormsApp1.Data;

namespace SportWinFormsApp1.Services;

public class Service<T> where T : class
{
    private readonly WorkoutContext _context;

    public Service(WorkoutContext context)
    {
        _context = context;
    }

    public List<T> GetAll()
    {
        return _context.Set<T>().ToList();
    }

    public List<T> Get(Predicate<T> predicate)
    {
        return _context
            .Set<T>()
            .ToList()
            .FindAll(predicate);
    }

    public T? GetById(int id)
    {
        return _context.Set<T>().Find(id);
    }

    public T Add(T entity)
    {
        _context.Set<T>().Add(entity);
        _context.SaveChanges();

        return entity;
    }
}

