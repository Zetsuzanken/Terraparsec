using UnityEngine;

public static class BackgroundTiler
{
    public static void Reposition(GameObject[] tiles, Vector3 cameraPosition, float tileWidth, float buffer)
    {
        float limit = (tileWidth / 2f) + buffer;
        Vector3 wrap = new(tileWidth * tiles.Length, 0f, 0f);

        foreach (GameObject tile in tiles)
        {
            Vector3 position = tile.transform.position;
            position.y = cameraPosition.y;

            float distanceX = position.x - cameraPosition.x;

            if (distanceX > limit)
            {
                position -= wrap;
            }
            else if (distanceX < -limit)
            {
                position += wrap;
            }

            tile.transform.position = position;
        }
    }
}
