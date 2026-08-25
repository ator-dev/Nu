namespace Debris
open System.Numerics
open Nu

//[<AutoOpen>]
//module PlayerShip2dExtensions =
//    type Entity with
//        member this.GetCharacter2dRightDirection world : Vector3 = this.Get (nameof this.Character2dRightDirection) world
//        member this.SetCharacter2dRightDirection (value : Vector3) world = this.Set (nameof this.Character2dRightDirection) value world
//        member this.Character2dRightDirection = lens (nameof this.Character2dRightDirection) this this.GetCharacter2dRightDirection this.SetCharacter2dRightDirection

/// Gives an entity the base behavior of a 2d physics-driven spaceship.
type PlayerShip2dDispatcher() =
    inherit BallBody2dDispatcher ()

    //static member Properties =
    //    [define Entity.Character2dRightDirection v3Right // NOTE: the default implementation assumes right is always v3Right, we add this property to allow it to be overridden.
    //     define Entity.Gravity GravityWorld] // NOTE: the default implementation makes characters have 3x gravity by default, we get rid of it here.

    override this.Render (_, entity, world) =
        let mutable transform = entity.GetTransform world
        let image = Assets.Default.Character2dIdle
        World.enqueueLayeredOperation2d
            { Elevation = transform.Elevation
              Horizon = transform.Horizon
              AssetTag = image
              RenderOperation2d =
                RenderSprite
                    { Transform = transform
                      InsetOpt = ValueNone
                      ClipOpt = ValueNone
                      Image = image
                      Color = Color.One
                      Blend = Transparent
                      Emission = Color.Zero
                      Flip = Unflipped }}
            world
