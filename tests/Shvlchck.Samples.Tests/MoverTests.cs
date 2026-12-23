using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Samples.ManySprites;

namespace Shvlchck.Samples.Tests;

public sealed class MoverTests
{
    [Fact]
    public void DotsKeepMovingAndStayInTheView()
    {
        RandomNumbers random = new(seed: 3);

        for (int count = 0; count < 100; count++)
        {
            Mover mover = Mover.CreateRandom(random);

            for (int step = 0; step < 2000; step++)
            {
                Vector3 before = mover.Position;
                mover.Move();

                Assert.Equal(before, mover.PreviousPosition);
                Assert.NotEqual(before, mover.Position);
                Assert.InRange(mover.Position.X, -8.6f, 8.6f);
                Assert.InRange(mover.Position.Y, -4.9f, 4.9f);
            }
        }
    }
}
