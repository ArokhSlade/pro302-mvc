using UnityEngine;
using Zenject;

public class SampleSceneInstaller : MonoInstaller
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
