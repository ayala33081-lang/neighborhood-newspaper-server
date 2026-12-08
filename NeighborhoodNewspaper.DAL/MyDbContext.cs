using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
       // מירי:!!
        // מירי : בענף שלך תמחקי את שתי השורות האלו שלא יהיה לנו בעיות במיזוגים
        // כאן כל אחת תוסיף בענף שלה את שורות ה-DbSet של הטבלאות שלה
    }
}
