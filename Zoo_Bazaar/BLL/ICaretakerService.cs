using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public interface ICaretakerService
    {
        DataTable LoadCaretakers();
        void AssignAnimal(int animalId, int caretakerId);
        DataTable LoadAnimalCaretakersRelation();
        void DeleteAnimalCaretakerRelation(int animalId, int caretakerId, string deletionReason);
        DataTable LoadDeletedAnimalCaretakersRelation();
    }
}
