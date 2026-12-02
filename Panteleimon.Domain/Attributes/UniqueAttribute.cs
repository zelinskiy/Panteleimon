using System;
using System.Collections.Generic;
using System.Text;

namespace Panteleimon.Domain.Attributes;

/// <summary>Field values should be unique across dataset</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class UniqueAttribute : Attribute;
