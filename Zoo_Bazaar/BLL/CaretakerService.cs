using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CaretakerService : ICaretakerService
    {
        private readonly ICaretakerRepository _caretakerRepository;

        public CaretakerService(ICaretakerRepository caretakerRepository)
        {
            _caretakerRepository = caretakerRepository;
        }
        public DataTable LoadCaretakers()
        {
            return _caretakerRepository.LoadCaretakers();
        }
        public DataTable LoadAnimalCaretakersRelation()
        {
            return _caretakerRepository.LoadAnimalCaretakersRelation();
        }
        public void AssignAnimal(int animalId, int caretakerId)
        {
            DateTime assignedDate = DateTime.Now; 
            bool success = _caretakerRepository.AssignAnimalToCaretaker(animalId, caretakerId, assignedDate);

            if (success)
            {
                Console.WriteLine("Animal assigned successfully!");
            }
            else
            {
                Console.WriteLine("Failed to assign animal.");
            }
        }
        public void DeleteAnimalCaretakerRelation(int animalId, int caretakerId, string deletionReason)
        {
            _caretakerRepository.DeleteAnimalCaretakerRelation(animalId, caretakerId, deletionReason);
        }

        public DataTable LoadDeletedAnimalCaretakersRelation()
        {
            return _caretakerRepository.LoadDeletedAnimalCaretakersRelation();
        }

    }
}
