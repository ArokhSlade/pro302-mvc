using UnityEngine;
using Zenject;

public class GameModelInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container
            .BindInterfacesAndSelfTo<GameModel>()
            .FromNew()
            .AsSingle()
            .NonLazy();
    }
}
