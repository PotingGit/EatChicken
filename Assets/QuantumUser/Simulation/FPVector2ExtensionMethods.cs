using Photon.Deterministic;

namespace Quantum
{
    /// <summary>
    /// 將 2D 向量旋轉指定角度（弧度）
    /// </summary>
    /// <param name="vector">要旋轉的原始向量</param>
    /// <param name="angle">旋轉角度（弧度，正值 = 逆時針）</param>
    /// <returns>旋轉後的新向量</returns>
    public static class FPVector2ExtensionMethods
    {
        public static FPVector2 Rotate(this FPVector2 vector, FP angle)
        {
            FP cos = FPMath.Cos(angle);
            FP sin = FPMath.Sin(angle);
            /* 旋轉矩陣公式：
             ┌ X' ┐   ┌ cos  -sin ┐   ┌ X ┐
             └ Y' ┘ = └ sin   cos ┘ × └ Y ┘
            
             展開後：
             X' = X*cos - Y*sin  （新的 X：原X往cos方向拉，減去Y的sin分量）
             Y' = X*sin + Y*cos  （新的 Y：原X往sin方向拉，加上Y的cos分量）
            */

            return new FPVector2(vector.X * cos - vector.Y * sin, vector.X * sin + vector.Y * cos);

        }
    }
    
}