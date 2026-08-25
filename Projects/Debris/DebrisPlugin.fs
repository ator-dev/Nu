namespace Debris
open Nu
open Debris

// this is a plugin for the Nu game engine that directs the execution of your application and editor.
type DebrisPlugin () =
    inherit NuPlugin ()

    // this exposes different editing modes in the editor.
    override this.EditModes =
        Map.ofList
            [("Title", fun world -> Game.SetGameState Title world)
             ("SpaceField", fun world -> Game.SetGameState SpaceField world)]
