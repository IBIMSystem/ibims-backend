using System;

public record NotFoundError(
    string method,
    string path,
    string error_type,
    string error_message,
    DateTime timestamp  
);