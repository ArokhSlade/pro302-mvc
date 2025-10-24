using Zenject;

public class SampleSceneInstaller : MonoInstaller
{


    public override void InstallBindings()
    {
        Container
            .Bind<GameModel>()  //wonach gefragt wird
            .To<GameModel>() //was geliefert wird
            .FromNewComponentOnNewGameObject()
            .UnderTransformGroup("ZenObjects")
            .AsSingle()  
            .NonLazy();
    }
}
