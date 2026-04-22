using Code.Entities;
using Code.FSM;
using Work.JES.Code.Notes;

namespace Code.Animals.State
{
    public class AnimalState : EntityState
    {
        protected Animal _animal;
        protected AnimalNavMovement _navMovement; 
        protected AnipangDataSO  _data;
            
        public AnimalState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _navMovement = _entity.GetCompo<AnimalNavMovement>();
            _animal = entity as Animal;
            _data = _animal.Data;
        }
    }
}