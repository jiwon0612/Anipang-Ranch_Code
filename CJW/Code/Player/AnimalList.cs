using System.Collections.Generic;
using Code.Animals;
using Code.CoreSystem;
using Code.Entities;
using UnityEngine;
using Work.JES.Code.Event;
using Work.JES.Code.TutorialSystem;

namespace Code.Player
{
    public class AnimalList : MonoBehaviour, IEntityCompo
    {
        public List<Animal> Animals { get; private set; }
        private Entity _entity;
        [SerializeField] private Animal tempAnimal;

        private void Awake()
        {
            if (Animals == null)
                Animals = new List<Animal>();
        }

        public void Initialize(Entity entity)
        {
            _entity = entity;
            if (Animals == null)
                Animals = new List<Animal>();
        }
        
        public void AddAnimal(Animal animal)
        {
            if (Animals == null)
                Animals = new List<Animal>();

            if (Animals.Count <= 0)
                animal.ChaseToTarget(_entity != null ? _entity.transform : transform);
            else
                animal.ChaseToTarget(Animals[Animals.Count - 1].transform);
            Animals.Add(animal);
            //Bus<TutorialActionEvent>.Raise(new TutorialActionEvent(TutorialType.PlaceAnipang));
        }
        
        public Animal RemoveAnimal(int index)
        {
            Animal animal = Animals[index];
            // 다음 동물이 있으면 체이싱 타겟을 제거되는 동물의 타겟으로 이어줌
            if (index < Animals.Count - 1)
            {
                var next = Animals[index + 1];
                next.ChaseToTarget(animal.ChaseTarget);
            }
            animal.ChaseToTarget(null);
            Animals.RemoveAt(index);
            return animal;
        }

        [ContextMenu("Test")]
        public void Test()
        {
            AddAnimal(tempAnimal);
        }
    }
}