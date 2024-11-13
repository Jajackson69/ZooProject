using System.Collections.Generic;

namespace DAL
{
    public class CategoryRepository : ICategoryRepository
    {
        // Method to get animal categories along with their species, locations, and diets
        public Dictionary<string, Dictionary<string, (string Location, string Diet)>> GetAnimalCategoriesWithDetails()
        {
            return new Dictionary<string, Dictionary<string, (string, string)>>
            {
                { "Mammals", new Dictionary<string, (string, string)>
                    {
                        { "Asian Elephant", ("Savannah Zone", "Herbivore") },
                        { "African Lion", ("Savannah Zone", "Carnivore") },
                        { "Gorilla", ("Rainforest Zone", "Herbivore") },
                        { "Grizzly Bear", ("Mountain Zone", "Omnivore") },
                        { "Red Kangaroo", ("Australian Outback Zone", "Herbivore") },
                        { "Common Hippopotamus", ("Wetlands Zone", "Herbivore") },
                        { "Siberian Tiger", ("Rainforest Zone", "Carnivore") },
                        { "Bornean Orangutan", ("Rainforest Zone", "Herbivore") },
                        { "American Bison", ("Grasslands Zone", "Herbivore") },
                        { "Giraffe", ("Savannah Zone", "Herbivore") }
                    }
                },
                { "Birds", new Dictionary<string, (string, string)>
                    {
                        { "Bald Eagle", ("Aviary Zone", "Carnivore") },
                        { "Scarlet Macaw", ("Rainforest Zone", "Herbivore") },
                        { "African Grey Parrot", ("Rainforest Zone", "Herbivore") },
                        { "Flamingo", ("Wetlands Zone", "Herbivore") },
                        { "Emperor Penguin", ("Aquatic Zone", "Carnivore") },
                        { "Great Horned Owl", ("Forest Zone", "Carnivore") },
                        { "Snowy Owl", ("Arctic Zone", "Carnivore") },
                        { "Toucan", ("Rainforest Zone", "Herbivore") },
                        { "Peacock", ("Aviary Zone", "Herbivore") },
                        { "Canary", ("Aviary Zone", "Herbivore") }
                    }
                },
                { "Reptiles", new Dictionary<string, (string, string)>
                    {
                        { "Green Iguana", ("Rainforest Zone", "Herbivore") },
                        { "Komodo Dragon", ("Reptile House", "Carnivore") },
                        { "American Alligator", ("Aquatic Zone", "Carnivore") },
                        { "King Cobra", ("Rainforest Zone", "Carnivore") },
                        { "Gila Monster", ("Desert Zone", "Carnivore") },
                        { "Chameleons", ("Rainforest Zone", "Carnivore") },
                        { "Gopher Tortoise", ("Wetlands Zone", "Herbivore") },
                        { "Ball Python", ("Reptile House", "Carnivore") },
                        { "Burmese Python", ("Reptile House", "Carnivore") },
                        { "Tuatara", ("Reptile House", "Herbivore") }
                    }
                },
                { "Amphibians", new Dictionary<string, (string, string)>
                    {
                        { "Poison Dart Frog", ("Rainforest Zone", "Carnivore") },
                        { "Red-Eyed Tree Frog", ("Rainforest Zone", "Carnivore") },
                        { "African Clawed Frog", ("Aquatic Zone", "Carnivore") },
                        { "Axolotl", ("Aquatic Zone", "Carnivore") },
                        { "Tiger Salamander", ("Wetlands Zone", "Carnivore") },
                        { "Bullfrog", ("Wetlands Zone", "Carnivore") },
                        { "Green Tree Frog", ("Rainforest Zone", "Herbivore") },
                        { "Japanese Fire-Bellied Newt", ("Aquatic Zone", "Carnivore") },
                        { "Eastern Tiger Salamander", ("Wetlands Zone", "Carnivore") },
                        { "Common Toad", ("Wetlands Zone", "Carnivore") }
                    }
                },
                { "Fish", new Dictionary<string, (string, string)>
                    {
                        { "Clownfish", ("Aquatic Zone", "Carnivore") },
                        { "Great White Shark", ("Aquatic Zone", "Carnivore") },
                        { "Nemo (Ocellaris Clownfish)", ("Aquatic Zone", "Carnivore") },
                        { "Asian Arowana", ("Aquatic Zone", "Carnivore") },
                        { "Piranha", ("Aquatic Zone", "Carnivore") },
                        { "Anglerfish", ("Aquatic Zone", "Carnivore") },
                        { "Lionfish", ("Aquatic Zone", "Carnivore") },
                        { "Rainbow Trout", ("Aquatic Zone", "Herbivore") },
                        { "Blue Tang", ("Aquatic Zone", "Herbivore") },
                        { "Guppy", ("Aquatic Zone", "Herbivore") }
                    }
                },
                { "Insects", new Dictionary<string, (string, string)>
                    {
                        { "Goliath Beetle", ("Insectarium", "Herbivore") },
                        { "Monarch Butterfly", ("Insectarium", "Herbivore") },
                        { "Giant Swallowtail", ("Insectarium", "Herbivore") },
                        { "Stick Insect", ("Insectarium", "Herbivore") },
                        { "Leafcutter Ant", ("Insectarium", "Herbivore") },
                        { "Honeybee", ("Insectarium", "Herbivore") },
                        { "Praying Mantis", ("Insectarium", "Carnivore") },
                        { "Atlas Moth", ("Insectarium", "Herbivore") },
                        { "Red Wiggler Earthworm", ("Insectarium", "Herbivore") },
                        { "Fiddler Crab", ("Insectarium", "Carnivore") }
                    }
                },
                { "Other Invertebrates", new Dictionary<string, (string, string)>
                    {
                        { "Giant Pacific Octopus", ("Aquatic Zone", "Carnivore") },
                        { "Sea Star", ("Aquatic Zone", "Carnivore") },
                        { "Jellyfish", ("Aquatic Zone", "Carnivore") },
                        { "Hermit Crab", ("Aquatic Zone", "Carnivore") },
                        { "Sea Urchin", ("Aquatic Zone", "Herbivore") },
                        { "Coral Polyps", ("Aquatic Zone", "Herbivore") },
                        { "Snails", ("Aquatic Zone", "Herbivore") },
                        { "Lobster", ("Aquatic Zone", "Carnivore") },
                        { "Cuttlefish", ("Aquatic Zone", "Carnivore") },
                        { "Anemone", ("Aquatic Zone", "Herbivore") }
                    }
                }
            };
        }
    }
}
