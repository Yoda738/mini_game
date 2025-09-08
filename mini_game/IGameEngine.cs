using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mini_game
{
    public interface IGameEngine
    {
        //B spwan method
        void SpawnGameObject(GameObject go);
        List<GameObject> Gameobjects { get; }

    }
}
