namespace Debris
open Nu

// this determines what state the game is in. To learn about ImSim in Nu, see -
// https://github.com/bryanedds/Nu/wiki/Immediate-Mode-for-Games-via-ImSim
type GameState =
    | Title
    | SpaceField

// this extends the Game API to expose GameState as a property.
[<AutoOpen>]
module DebrisExtensions =
    type Game with
        member this.GetGameState world : GameState = this.Get (nameof Game.GameState) world
        member this.SetGameState (value : GameState) world = this.Set (nameof Game.GameState) value world
        member this.GameState = lens (nameof Game.GameState) this this.GetGameState this.SetGameState

// this is the dispatcher that customizes the top-level behavior of our game.
type DebrisDispatcher () =
    inherit GameDispatcherImSim ()

    // here we define default property values
    static member Properties =
        //[define Game.GameState Title]
        [define Game.GameState SpaceField]

    // here we define the game's top-level behavior
    override this.Process (game, world) =

        let behavior = Dissolve (Constants.Dissolve.Default, None)

        // declare title screen
        //World.doScreen<TitleDispatcher> Simulants.TitleScreen.Name (game.GetGameState world = Title) behavior [] world |> ignore
        //if World.doSubscriptionAny "SwitchScreen" Simulants.TitleScreenPlay.ClickEvent world then game.SetGameState SpaceField world

        // declare toy box screen
        World.doScreen<SpaceFieldDispatcher> Simulants.SpaceField.Name (game.GetGameState world = SpaceField) behavior [] world |> ignore

        // when not in editor, handle close window button or Alt+F4
        if world.Unaccompanied then
            if  World.doSubscriptionAny "Exit" game.ExitRequestEvent world ||
                World.isKeyboardAltDown world && World.isKeyboardKeyDown KeyboardKey.F4 world then
                World.exit world
