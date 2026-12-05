using System.Collections.Generic;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	internal static class GifDecoder
	{
		internal static List<KeyValuePair<Color32[], float>> Decode(byte[] b, out int W, out int H)
		{
			List<KeyValuePair<Color32[], float>> list = new List<KeyValuePair<Color32[], float>>();
			int num = 6;
			W = b[num] | (b[num + 1] << 8);
			H = b[num + 2] | (b[num + 3] << 8);
			int num2 = b[num + 4];
			int num3 = b[num + 5];
			num += 7;
			Color32[] array = null;
			if ((num2 & 0x80) != 0)
			{
				int num4 = 1 << (num2 & 7) + 1;
				array = ReadCT(b, num, num4);
				num += num4 * 3;
			}
			Color32[] array2 = new Color32[W * H];
			Color32[] array3 = null;
			int num5 = 10;
			int num6 = -1;
			int num7 = 0;
			while (num < b.Length)
			{
				switch ((int)b[num++])
				{
				case 33:
				{
					int num25 = b[num++];
					if (num25 == 249 && b[num] >= 4)
					{
						int num26 = b[num + 1];
						num7 = (num26 >> 2) & 7;
						num5 = b[num + 2] | (b[num + 3] << 8);
						num6 = (((num26 & 1) == 0) ? (-1) : b[num + 4]);
					}
					int num27;
					for (; num < b.Length; num += num27)
					{
						num27 = b[num++];
						if (num27 == 0)
						{
							break;
						}
					}
					continue;
				}
				case 44:
				{
					int num8 = b[num] | (b[num + 1] << 8);
					int num9 = b[num + 2] | (b[num + 3] << 8);
					int num10 = b[num + 4] | (b[num + 5] << 8);
					int num11 = b[num + 6] | (b[num + 7] << 8);
					int num12 = b[num + 8];
					num += 9;
					Color32[] array4 = array;
					if ((num12 & 0x80) != 0)
					{
						int num13 = 1 << (num12 & 7) + 1;
						array4 = ReadCT(b, num, num13);
						num += num13 * 3;
					}
					bool flag = (num12 & 0x40) != 0;
					int minCode = b[num++];
					List<byte> list2 = new List<byte>();
					int num14;
					for (; num < b.Length; num += num14)
					{
						num14 = b[num++];
						if (num14 == 0)
						{
							break;
						}
						for (int i = 0; i < num14 && num + i < b.Length; i++)
						{
							list2.Add(b[num + i]);
						}
					}
					int[] array5 = Lzw(list2, minCode, num10 * num11);
					if (num7 == 3)
					{
						array3 = (Color32[])array2.Clone();
					}
					if (array4 != null)
					{
						int num15 = 0;
						int num16 = 0;
						int num17 = 8;
						for (int j = 0; j < num11; j++)
						{
							int num18 = j;
							if (flag)
							{
								num18 = num15;
								num15 += num17;
								while (num15 >= num11 && num16 < 3)
								{
									num16++;
									int num19;
									switch (num16)
									{
									case 1:
										num19 = 4;
										break;
									case 2:
										num19 = 2;
										break;
									default:
										num19 = 1;
										break;
									}
									num15 = num19;
									int num20;
									switch (num16)
									{
									case 1:
										num20 = 8;
										break;
									case 2:
										num20 = 4;
										break;
									default:
										num20 = 2;
										break;
									}
									num17 = num20;
								}
							}
							int num21 = num9 + num18;
							if (num21 < 0 || num21 >= H)
							{
								continue;
							}
							for (int k = 0; k < num10; k++)
							{
								int num22 = num8 + k;
								if (num22 < 0 || num22 >= W)
								{
									continue;
								}
								int num23 = j * num10 + k;
								if (num23 < array5.Length)
								{
									int num24 = array5[num23];
									if (num24 != num6 && num24 < array4.Length)
									{
										ref Color32 reference = ref array2[(H - 1 - num21) * W + num22];
										reference = array4[num24];
									}
								}
							}
						}
					}
					list.Add(new KeyValuePair<Color32[], float>((Color32[])array2.Clone(), (float)((num5 > 1) ? num5 : 10) / 100f));
					switch (num7)
					{
					case 2:
					{
						Color32 color;
						if (num6 >= 0)
						{
							color = new Color32(0, 0, 0, 0);
						}
						else
						{
							color = ((array == null || num3 >= array.Length) ? new Color32(0, 0, 0, byte.MaxValue) : array[num3]);
						}
						for (int l = num9; l < num9 + num11 && l < H; l++)
						{
							for (int m = num8; m < num8 + num10 && m < W; m++)
							{
								array2[(H - 1 - l) * W + m] = color;
							}
						}
						break;
					}
					case 3:
						if (array3 != null)
						{
							array2 = array3;
						}
						break;
					}
					num6 = -1;
					num7 = 0;
					num5 = 10;
					if (list.Count < 300)
					{
						continue;
					}
					break;
				}
				}
				break;
			}
			return list;
		}

		private static Color32[] ReadCT(byte[] b, int p, int n)
		{
			Color32[] array = new Color32[n];
			for (int i = 0; i < n; i++)
			{
				ref Color32 reference = ref array[i];
				reference = new Color32(b[p + i * 3], b[p + i * 3 + 1], b[p + i * 3 + 2], byte.MaxValue);
			}
			return array;
		}

		private static int[] Lzw(List<byte> data, int minCode, int count)
		{
			int[] array = new int[count];
			int num = 0;
			int num2 = 1 << minCode;
			int num3 = num2 + 1;
			int num4 = minCode + 1;
			int num5 = num3 + 1;
			int[] array2 = new int[4096];
			byte[] array3 = new byte[4096];
			byte[] array4 = new byte[4097];
			for (int i = 0; i < num2; i++)
			{
				array2[i] = -1;
				array3[i] = (byte)i;
			}
			int num6 = -1;
			int num7 = 0;
			int j = 0;
			int num8 = 0;
			int num9 = 0;
			while (num < count)
			{
				for (; j < num4; j += 8)
				{
					if (num9 >= data.Count)
					{
						return array;
					}
					num8 |= data[num9++] << j;
				}
				int num10 = num8 & ((1 << num4) - 1);
				num8 >>= num4;
				j -= num4;
				if (num10 == num2)
				{
					num4 = minCode + 1;
					num5 = num3 + 1;
					num6 = -1;
					continue;
				}
				if (num10 == num3)
				{
					break;
				}
				if (num6 == -1)
				{
					if (num10 >= num2)
					{
						break;
					}
					array[num++] = num10;
					num6 = num10;
					num7 = num10;
					continue;
				}
				int num11 = num10;
				int num12 = 0;
				if (num10 >= num5)
				{
					array4[num12++] = (byte)num7;
					num11 = num6;
				}
				while (num11 >= num2 && num12 < 4096)
				{
					array4[num12++] = array3[num11];
					num11 = array2[num11];
				}
				num7 = num11;
				array4[num12++] = (byte)num11;
				while (num12 > 0 && num < count)
				{
					array[num++] = array4[--num12];
				}
				if (num5 < 4096)
				{
					array2[num5] = num6;
					array3[num5] = (byte)num7;
					num5++;
					if (num5 == 1 << num4 && num4 < 12)
					{
						num4++;
					}
				}
				num6 = num10;
			}
			return array;
		}
	}
}
