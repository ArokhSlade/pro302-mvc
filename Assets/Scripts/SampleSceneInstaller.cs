using Zenject;

public class SampleSceneInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container
            .BindInterfacesAndSelfTo<GameModel>()
            .FromMethod<GameModel>((_) => FindFirstObjectByType<GameModelProxy>().model)
            .AsSingle()  
            .NonLazy();
    }
}
