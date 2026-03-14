using BusinessObject;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository.Implements
{
    public class RecipeTypeRepository : GenericRepository<RecipeType>, IRecipeTypeRepository
    {
        public RecipeTypeRepository(FoodForumDbContext context) : base(context)
        {
        }
    }
}
