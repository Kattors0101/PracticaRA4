using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaRA4.model
{
    public interface GestorSerie
    {
        Task<IEnumerable<Serie>> GetSeriesAsync();
    }
}
