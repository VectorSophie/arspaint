using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Pinta.Core.Tests;

[TestFixture]
internal sealed class TranslationsAvailableLanguagesTest
{
	private string temp_dir = null!;

	[SetUp]
	public void SetUp ()
	{
		temp_dir = Path.Combine (Path.GetTempPath (), "pinta-locale-test-" + Guid.NewGuid ().ToString ("N"));
		Directory.CreateDirectory (temp_dir);
	}

	[TearDown]
	public void TearDown ()
	{
		if (Directory.Exists (temp_dir))
			Directory.Delete (temp_dir, recursive: true);
	}

	[Test]
	public void MissingLocaleDirectoryReturnsNoLanguages ()
	{
		string missing = Path.Combine (temp_dir, "does-not-exist");
		Assert.That (Translations.GetAvailableLanguages (missing), Is.Empty);
	}

	[Test]
	public void EmptyLocaleDirectoryPathReturnsNoLanguages ()
	{
		Assert.That (Translations.GetAvailableLanguages (string.Empty), Is.Empty);
	}

	[Test]
	public void OnlyFoldersWithPintaCatalogAreListed ()
	{
		Directory.CreateDirectory (Path.Combine (temp_dir, "fr", "LC_MESSAGES"));
		File.WriteAllBytes (Path.Combine (temp_dir, "fr", "LC_MESSAGES", "pinta.mo"), []);
		Directory.CreateDirectory (Path.Combine (temp_dir, "de", "LC_MESSAGES"));
		File.WriteAllBytes (Path.Combine (temp_dir, "de", "LC_MESSAGES", "other.mo"), []);

		Assert.That (Translations.GetAvailableLanguages (temp_dir).ToArray (), Is.EquivalentTo (new[] { "fr" }));
	}
}
