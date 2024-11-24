using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface ICaretakerRepository
    {
        DataTable LoadCaretakers();
        bool AssignAnimalToCaretaker(int animalId, int caretakerId, DateTime assignedDate);
        DataTable LoadAnimalCaretakersRelation();
        void DeleteAnimalCaretakerRelation(int animalId, int caretakerId, string deletionReason);
        DataTable LoadDeletedAnimalCaretakersRelation();
    }
}
