using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banca.Transazioni.Shared
{
   
    public class EsitoBonificoDto
    {
        public Guid Id { get; set; } // O Guid, deve avere lo stesso identico tipo di Bonifico.Id
        public StatiBonifico Stato { get; set; } // "Eseguito" oppure "Rifiutato"
        
    }
}
