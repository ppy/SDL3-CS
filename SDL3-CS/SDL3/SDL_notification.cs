// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;

namespace SDL
{
    [Typedef]
    public enum SDL_NotificationID : UInt32;

    public partial class SDL3
    {
        public static unsafe SDL_NotificationID SDL_ShowNotification([NativeTypeName("const char *")] byte* title, [NativeTypeName("const char *")] byte* message, SDL_Surface* image, params SDL_NotificationAction[] actions)
        {
            fixed (SDL_NotificationAction* actionsPtr = actions)
                return SDL_ShowNotification(title, message, image, actionsPtr, actions.Length);
        }
    }
}
