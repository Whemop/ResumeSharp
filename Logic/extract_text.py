"""


"""

from pypdf import PdfReader

def extract_text_from_pdf(pdf_path):
    # Open the PDF file in read-binary mode
    with open(pdf_path, 'rb') as file:
        reader = PdfReader(file)
        full_text = ""
        # Iterate through all pages and extract text
        for page in reader.pages:
            full_text += page.extract_text() or "" # Use "" in case a page has no extractable text
        return full_text