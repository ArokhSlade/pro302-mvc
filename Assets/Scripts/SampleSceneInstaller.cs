using UnityEngine;
using Zenject;

public class SampleSceneInstaller : MonoInstaller
{


    public override void InstallBindings()
    {
        Container
            .Bind<GameModel>()  //wonach gefragt wird
            .To<GameModel>() //was geliefert wird
            .FromMethod(() => FindFirstObjectByType<GameModelProxy>().model)
            //.UnderTransformGroup("ZenObjects")
            .AsSingle()  
            .NonLazy();
    }
}
