using Unity.Collections;
using UnityEngine;
using UnityEngine.U2D;

namespace HHG.Common.Runtime
{
    public static class SpriteExtensions
    {
        public static Color[,] GetPixels(this Sprite sprite)
        {
            Texture2D texture = sprite.texture;
            Rect rect = sprite.textureRect;
            int width = (int)rect.width;
            int height = (int)rect.height;

            Color[] pixels1D = texture.GetPixels((int)rect.x, (int)rect.y, width, height);
            Color[,] pixels2D = new Color[width, height];

            SpritePackingRotation rotation = sprite.packed ? sprite.packingRotation : SpritePackingRotation.None;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    int tx = x, ty = y;

                    if (rotation == SpritePackingRotation.FlipHorizontal)
                    {
                        tx = width - 1 - x;
                    }
                    else if (rotation == SpritePackingRotation.FlipVertical)
                    {
                        ty = height - 1 - y;
                    }
                    else if (rotation == SpritePackingRotation.Rotate180)
                    {
                        tx = width - 1 - x;
                        ty = height - 1 - y;
                    }

                    pixels2D[tx, ty] = pixels1D[index];
                }
            }

            return pixels2D;
        }

        public static Vector4 GetUVs(this Sprite sprite)
        {
            Rect rect = sprite.textureRect;
            Vector2 size = new Vector2(sprite.texture.width, sprite.texture.height);

            return new Vector4(
                rect.xMin / size.x, // Min X
                rect.yMin / size.y, // Min Y
                rect.xMax / size.x, // Max X
                rect.yMax / size.y  // Max Y
            );
        }

        // The bind pose maps the sprite's local space into the named bone's space, so a renderer parented
        // to that bone with this as its local matrix lines up exactly as the rig would skin it.
        public static bool TryGetBindPose(this Sprite sprite, string boneName, out Matrix4x4 bindPose)
        {
            SpriteBone[] bones = sprite.GetBones();
            NativeSlice<Matrix4x4> bindPoses = sprite.GetBindPoses();

            for (int i = 0; i < bones.Length && i < bindPoses.Length; i++)
            {
                if (bones[i].name == boneName)
                {
                    bindPose = bindPoses[i];
                    return true;
                }
            }

            bindPose = Matrix4x4.identity;
            return false;
        }
    }
}