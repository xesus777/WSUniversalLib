using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public static int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount) 
        {
            if (count <= 0 || price <= 0f || discount < 0f || discount >= 100f)
            {
                return -1;
            }

            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 2.3;
                    break;
                case 2:
                    categoryCoefficient = 4.5;
                    break;
                default:
                    return -1;
            }

            double insurancePercent;
            switch (supplierId)
            {
                case 1:
                    insurancePercent = 0.1;
                    break;
                case 2:
                    insurancePercent = 0.5;
                    break;
                default:
                    return -1;
            }

            double finalPrice = price * (1.0 - discount / 100.0);
            double baseOrderVolume = count * finalPrice * categoryCoefficient;
            double totalOrderVolume = baseOrderVolume / (1.0 - insurancePercent / 100.0);

            return (int)Math.Ceiling(totalOrderVolume);
        }
    }
}
