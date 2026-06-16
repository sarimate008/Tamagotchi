using Models.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Tamagochi.CharacterRepository
{
    public class SaveManager
    {
        private string filePath = Path.Combine(Directory.GetCurrentDirectory(), "characters.json");


        public void Save(BaseModel character)
        {
            character.LastPlayed = DateTime.Now;

            var characters = GetCharacters();

            var existing = characters.FirstOrDefault(c => c.Id == character.Id);

            if (existing != null)
            {
                characters.Remove(existing);
            }

            characters.Add(character);
            SaveAll(characters);
        }

        private void SaveAll(List<BaseModel> characters)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true
            };

            string json = JsonSerializer.Serialize(characters, options);
            File.WriteAllText(filePath, json);
        }

        public List<BaseModel> GetCharacters()
        {
            if (!File.Exists(filePath))
            {
                return new List<BaseModel>();
            }

            string json = File.ReadAllText(filePath);

            var characters = JsonSerializer.Deserialize<List<BaseModel>>(json);

            var aliveCharacters = characters.Where(c => !c.IsDead()).ToList();

            if (aliveCharacters.Count != characters.Count)
            {
                SaveAll(aliveCharacters);
            }

            return aliveCharacters;
        }

        public BaseModel? GetById(Guid id)
        {
            return GetCharacters().FirstOrDefault(c => c.Id == id);
        }

        public void Update(BaseModel updatedCharacter)
        {
            var characters = GetCharacters();

            var index = characters.FindIndex(c => c.Id == updatedCharacter.Id);

            if (index == -1)
            {
                throw new Exception("character not found");
            }

            characters[index] = updatedCharacter;

            SaveAll(characters);
        }

        public void Delete(Guid id)
        {
            var characters = GetCharacters();
            var character = characters.FirstOrDefault(c => c.Id == id);
            if (character != null)
            {
                characters.Remove(character);
                SaveAll(characters);
            }
         
        }
    }
}
