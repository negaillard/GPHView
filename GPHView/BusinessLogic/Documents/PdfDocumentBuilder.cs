using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;

namespace BusinessLogic.Documents
{
	public abstract class PdfDocumentBuilder
	{
		protected MigraDoc.DocumentObjectModel.Document _document;
		protected MigraDoc.DocumentObjectModel.Section _section;

		public MigraDoc.DocumentObjectModel.Document BuildDocument()
		{
			_document = new MigraDoc.DocumentObjectModel.Document();
			_document.Info.Title = GetTitle();

			DefineStyles();

			_section = _document.AddSection();

			AddHeader();
			AddBody();
			AddFooter();

			return _document;
		}

		protected virtual void DefineStyles()
		{
			var style = _document.Styles[StyleNames.Normal];
			style.Font.Name = "Segoe UI";
			style.Font.Size = 12;

			var heading1 = _document.Styles[StyleNames.Heading1];
			heading1.Font.Size = 16;
			heading1.Font.Bold = true;
			heading1.ParagraphFormat.SpaceAfter = "1cm";
		}

		protected virtual void AddHeader()
		{
			var paragraph = _section.AddParagraph(GetTitle(), "Heading1");
			paragraph.Format.Alignment = ParagraphAlignment.Center;
		}

		protected abstract void AddBody();

		protected virtual void AddFooter()
		{
			_section.AddParagraph("Подпись сторон: _________________________").Format.SpaceBefore = "2cm";
		}

		protected abstract string GetTitle();
	}
}
