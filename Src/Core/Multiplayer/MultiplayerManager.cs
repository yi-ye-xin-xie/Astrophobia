using Godot;

public partial class MultiplayerManager : Node
{
    private const int Port = 25565;
    private const int MaxClients = 20;
    private const string PlayerScenePath = "res://instances/player.tscn";

    private ENetMultiplayerPeer _peer;
    private PackedScene _playerScene;
    private MultiplayerSpawner _playerSpawner;

    public override void _Ready()
    {
        base._Ready();

        _playerScene = GD.Load<PackedScene>(PlayerScenePath);
        if (_playerScene == null)
        {
            GD.PushError($"无法加载玩家场景：{PlayerScenePath}");
            return;
        }

        Multiplayer.PeerConnected += OnPeerConnected;
    }

    private void ConfigurePlayerSpawner()
    {
        _playerSpawner = GetTree().CurrentScene
            .GetNode<MultiplayerSpawner>("MultiplayerSpawner");
        _playerSpawner.SpawnFunction = new Callable(this, nameof(CreatePlayer));
    }

    private void OnPeerConnected(long peerId)
    {
        if (Multiplayer.IsServer())
            SpawnPlayer(peerId);
    }

    private void SpawnPlayer(long peerId)
    {
        if (!Multiplayer.IsServer())
            return;

        _playerSpawner.Spawn((int)peerId);
    }

    public Node CreatePlayer(Variant data)
    {
        int peerId = (int)data;
        var player = _playerScene.Instantiate<Astrophobia.Player.Player>();

        player.Name = peerId.ToString();
        player.Initialize(peerId);
        return player;
    }

    public Error Host()
    {
        ConfigurePlayerSpawner();

        _peer = new ENetMultiplayerPeer();
        Error error = _peer.CreateServer(Port, MaxClients);
        if (error != Error.Ok)
        {
            GD.PushError($"创建服务器失败，错误码：{error}");
            return error;
        }

        Multiplayer.MultiplayerPeer = _peer;
        SpawnPlayer(Multiplayer.GetUniqueId());
        return Error.Ok;
    }

    public Error Client()
    {
        ConfigurePlayerSpawner();

        _peer = new ENetMultiplayerPeer();
        Error error = _peer.CreateClient("127.0.0.1", Port);
        if (error != Error.Ok)
        {
            GD.PushError($"创建客户端失败，错误码：{error}");
            return error;
        }

        Multiplayer.MultiplayerPeer = _peer;
        return Error.Ok;
    }
}
