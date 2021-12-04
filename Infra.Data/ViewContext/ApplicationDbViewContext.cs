using MES.Domain.Models;
using MES.Domain.Views;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MES.Infra.Data.Context
{
    public partial class ApplicationDbContext 
    {
        public DbSet<SystemUserListView> SystemUserListView { get; set; }
    }
}
