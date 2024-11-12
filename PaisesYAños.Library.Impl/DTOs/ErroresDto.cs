using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaisesYAños.Library.Impl.DTOs
{
    public class ErroresDto
    {
        public bool hasErrors
        {
            get
            {
                return ErrorCodes.Count > 0;
            }
        }
        public List<int> ErrorCodes = new();
    }
}
