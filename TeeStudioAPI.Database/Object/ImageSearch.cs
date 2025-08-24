using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeeStudioAPI.Database.Object
{
    public class ImageSearch
    {
        public int UserId { get; set; }
        public bool? IsUpload { get; set; }
        public bool? IsAll { get; set; }
    }
}
