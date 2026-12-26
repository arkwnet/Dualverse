using System.Collections.Generic;
using System.Globalization;

namespace Dualverse
{
	internal class LanguageList
	{
		private const string DefaultCode = "en-US";
		private List<Language> languageList = new List<Language>();

		public LanguageList()
		{
			languageList.Add(new Language("日本語", "ja-JP", "Yu Gothic UI"));
			languageList.Add(new Language("English", "en-US", "Segoe UI"));
			languageList.Add(new Language("简体中文", "zh-CN", "Microsoft YaHei UI"));
			languageList.Add(new Language("繁體中文", "zh-TW", "Microsoft JhengHei UI"));
		}

		public int Count()
		{
			return languageList.Count;
		}

		public Language Get(int index)
		{
			return languageList[index];
		}

		public bool Contains(string code)
		{
			return languageList.Exists(language => language.Code == code);
		}

		public string FindClosestCode(CultureInfo cultureInfo)
		{
			for (CultureInfo current = cultureInfo; current.Name != ""; current = current.Parent) {
				foreach (Language language in languageList) {
					for (CultureInfo supported = new CultureInfo(language.Code); supported.Name != ""; supported = supported.Parent) {
						if (supported.Name == current.Name) {
							return language.Code;
						}
					}
				}
			}
			return DefaultCode;
		}
	}
}
