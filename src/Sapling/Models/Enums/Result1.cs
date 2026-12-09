using System;
using System.Text.Json.Serialization;
using Sapling.Core.Enum;

namespace Sapling.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Result1>))]
public sealed class Result1 : OpenStringEnum<Result1>
{
    private Result1(string value) : base(value)
    {
    }

    public static readonly Result1 Success = new("success");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else otherwise(Value);
    }
}
