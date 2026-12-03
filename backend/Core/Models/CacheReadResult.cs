namespace Core.Models;

public readonly record struct CacheReadResult<T>(
    bool Succeeded,
    bool Found,
    T? Value);
