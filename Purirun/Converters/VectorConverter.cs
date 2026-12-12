using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Converters
{
    public class VectorConverter : ValueConverter<float[], byte[]>
    {
        public VectorConverter()
            : base(
                  vector => vector.SelectMany(BitConverter.GetBytes).ToArray(),
                  bytes => bytes.Chunk(4).Select(b => BitConverter.ToSingle(b, 0)).ToArray())
        { }
    }
}
