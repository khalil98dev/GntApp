using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_Core;

namespace BL_Core
{
    public class clsPackArticle
    {
        public static IEnumerable<PackArticlesDTO.PackArticleInfoDTO> GetPackArticlesByID(int PackID)
        {
            return clsPackArticlesData.GetPackArticlesByPackID(PackID);    
        }


    }
}
