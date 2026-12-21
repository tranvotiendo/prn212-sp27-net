using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManager.Entities
{
    public class Subject
    {
        public string Code { get; set; }
        public string NameEng { get; set; }
        public string NameVie { get; set; }
        public int Credits { get; set; }
        public string Description { get; set; }
    }
}
