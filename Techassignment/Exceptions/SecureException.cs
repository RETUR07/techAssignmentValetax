namespace Techassignment.Exceptions;

/// <summary>
/// Custom exception for secure/business logic errors
/// </summary>
public class SecureException : Exception
{
    public SecureException(string message) : base(message)
    {
    }
    
    public SecureException(string message, Exception? innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when a node has children and cannot be deleted
/// </summary>
public class NodeHasChildrenException : SecureException
{
    public NodeHasChildrenException(string message) : base(message)
    {
    }
}

/// <summary>
/// Exception thrown when a node name is not unique among siblings
/// </summary>
public class DuplicateNodeNameException : SecureException
{
    public DuplicateNodeNameException(string message) : base(message)
    {
    }
}

/// <summary>
/// Exception thrown when a tree is not found
/// </summary>
public class TreeNotFoundException : SecureException
{
    public TreeNotFoundException(string message) : base(message)
    {
    }
}

/// <summary>
/// Exception thrown when a node is not found
/// </summary>
public class NodeNotFoundException : SecureException
{
    public NodeNotFoundException(string message) : base(message)
    {
    }
}