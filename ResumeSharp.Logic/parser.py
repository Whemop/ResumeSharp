# ---------------------------- IMPORTS ----------------------------
#==========================================================================================================================================
"""
    Dependencies
    ------------
    re: Is a standard Python library
    json: Is a standard Python library
    unicodedata: Is a standard Python library
"""
import re
from json import load

# ImportError: Failed to load a module
try:
    import spacy
    nlp = spacy.load("en_core_web_trf")  # Spacy large model
except (ImportError, OSError):
    spacy = None
    print("Module 'spacy' is not installed", "Run pip install spacy", "Read README.md and requirements.txt for instructions")
    print("Module 'nlp' may not be installed", "Run python -m spacy download en_core_web_trf")

try:
    from sentence_transformers import SentenceTransformer, util
    model = SentenceTransformer('all-MiniLM-L6-v2')  # SentenceTransformer model
except ImportError:
    sentence_transformers = None
    SentenceTransformer = None
    util = None
    print("Module 'sentence_transformers' is not installed", "Run pip install -U sentence_transformers", "Read README.md and requirements.txt for instructions")

#==========================================================================================================================================







# ---------------------------- EXTRACT FILE ----------------------------
#==========================================================================================================================================
"""
    Allows path extension of ".pdf", ".docx", ".doc", ".txt"
    
    Package Dependencies Used:
     - from pathlib import Path
     - import docx
     - from spire.doc import Document
     
"""
def extract_page_text(page):
    # Get page height and width
    page_height = page.height
    page_width = page.width

    # Used to extract individual words along with their exact coordinates from a PDF page
    word_list = page.extract_words()
    # How far to search the page
    search_distance = page_width * 0.45
    # x0 represents the distance from the left hand side of the page
    word_distance = sorted(word["x0"] for word in word_list if word["x0"] <= search_distance)

    # Find large gaps
    p = max(zip(word_distance, word_distance[1:]), key=lambda x: x[1] - x[0])
    result = (p, p[1] - p[0])
    if result[1] < 25 or result[0] is None:
        return page.extract_text()

    # Get middle point of gap and split between sidebar and body
    boundary = (result[0][0] + result[0][1]) / 2.0
    body_text = page.crop((boundary, 0, page_width, page_height)).extract_text()
    sidebar_text = page.crop((0, 0, boundary, page_height)).extract_text()
    sidebar_text = re.sub(r"\(cid:\d+\)", "", sidebar_text)

    # Sidebar first, then body — downstream parsers see name/contact/skills
    parts = [text for text in (sidebar_text, body_text)]
    return "\n".join(parts)

def extract_resume_file(resume_path):
    allowed_extension = {".pdf", ".docx", ".doc", ".txt"}

    try:
        from pathlib import Path
    except ImportError:
        raise ImportError("Extracting resume requires pathlib. View in requirements.txt. Install it with: pip install pathlib")

    # find resume path
    path = Path(resume_path)
    if not path.exists():
        raise FileNotFoundError(f"Resume file can't be found at: {resume_path}")
    if not path.is_file():
        raise ImportError(f"No file found at: {resume_path}")

    # get extension type and check
    ext = path.suffix.lower()
    if ext not in allowed_extension:
        raise ImportError(f"Unsupported file type provided: {ext}" f"Supported file type include:{','.join(allowed_extension)}")

    # if text extension is a PDF
    if ext == ".pdf":
        try:
            import pdfplumber
        except ImportError:
            raise ImportError("Extracting PDF requires pdfplumber. View in requirements.txt. Install it with: pip install pdfplumber")

        reader = pdfplumber.open(str(path))
        if not reader.pages:
            raise ImportError("Provide file is empty")

        try:
            file_contents = ""
            for page in reader.pages:
                # Case Error: New extraction to handle if there is a sidebar PDF
                text = extract_page_text(page)
                if text:
                    file_contents += text + "\n"
            if not file_contents:
                raise ImportError("Provide file is empty")
        except ImportError:
            raise ImportError("Error during .txt file extraction. Please Try Again")

        return file_contents

    # if text extension is a docx
    elif ext == ".docx":
        try:
            import docx
        except ImportError:
            raise ImportError("Extracting docx requires python-docx. View in requirements.txt. Install it with: pip install python-docx")

        try:
            doc = docx.Document(str(path))
            file_contents = ""
            for para in doc.paragraphs:
                file_contents += para.text + "\n"
            # file_contents = [para.text for para in doc.paragraphs]
            if not file_contents:
                raise ImportError("Provide file is empty")
        except ImportError:
            raise ImportError("Error during.docx file extraction. Please Try Again")

        return file_contents

    # if text extension is a doc
    elif ext == ".doc":
        try:
            from spire.doc import Document
        except ImportError:
            raise ImportError("Error: Extracting docx requires python-docx. View in requirements.txt. Install it with: pip install python-docx")

        try:
            doc = Document()
            doc.LoadFile(path)
            file_contents = doc.GetText()
            doc.Close()

            if not file_contents:
                raise ImportError("Error during.docx file extraction")
        except ImportError:
            raise ImportError("Error during .doc file extraction. Please Try Again")

        return file_contents

    # if text extension is a txt
    elif ext == ".txt":
        try:
            with open(path, 'r', encoding='utf-8') as f:
                file_contents = f.read()
            if not file_contents:
                raise ImportError("Provide file is empty")
        except ImportError:
            raise ImportError("Error during .txt file extraction. Please Try Again")

        return file_contents

    else:
        raise ImportError("Error during file extraction")

#==========================================================================================================================================







# ---------------------------- TEXT CLEANING AND PREPROCESSING ----------------------------
#==========================================================================================================================================
def text_preprocessing(text):
    # Remove leader markers from text file using regex
    leading_markers_regex = r"^[\-*•▪▸►‣]\s*"
    cleaned_text = re.sub(leading_markers_regex, "", text, flags=re.MULTILINE)

    text_lines = []
    for line in cleaned_text.splitlines(): # split multiline in a list
        clean_line = line.strip() #clean line ends whitespace

        whitespace_regex = r'\s+' #check for whitespace in line
        remove_whitespace = re.sub(whitespace_regex, " ", line)

        # Removes mid-line markers
        multi_markers_regex = r"(?<=\S)\s*([\-*•▪▸►‣])\s*"
        new_line = re.sub(multi_markers_regex, ", ", remove_whitespace)

        # check if line is a continuation from prev line
        if text_lines and not clean_line[0].isupper():
            prev_line = text_lines.pop()
            text_lines.append(f"{prev_line} {clean_line}")
        else:
            text_lines.append(new_line)

    # rejoin the text lines into a file
    preprocessed_text = "\n".join(text_lines)
    return preprocessed_text

#==========================================================================================================================================








# ---------------------------- Text Normalizer ----------------------------
#==========================================================================================================================================
def text_normalizer(line):
    # all lower text
    clean_line = line.strip().lower()

    # whitespace
    whitespace_regex = r'\s+'
    clean_line = re.sub(whitespace_regex, " ", clean_line)  # remove any middle whitespace

    # any leftover markers
    multi_markers_regex = r'(?<=\S)\s*([\-\*\•])\s*'
    clean_line = re.sub(multi_markers_regex, ", ", clean_line)

    # any leftover markers
    remove_markers_regex = r'^[\-\*\•]\s*'
    clean_line = re.sub(remove_markers_regex, "", clean_line, flags=re.MULTILINE)

    return clean_line

#==========================================================================================================================================




# ---------------------------- Extract User info ----------------------------
#==========================================================================================================================================

# Common resume regexs
email_pattern = re.compile(r'\b[A-Za-z0-9._%+-]+\s*@\s*[A-Za-z0-9.-]+\s*(?:\.\s*[A-Za-z]{2,})+\b')
phone_pattern = re.compile(r"[+(]?[\d\s\-().]{7,15}\d")
links_pattern = re.compile(r'(https?://\S+|www\.\S+)')
addresses_pattern = re.compile(r'\d{1,5}\s+\w+(\s\w+)*\s(?:Street|St|Avenue|Ave|Road|Rd|Boulevard|Blvd|Lane|Ln|Drive|Dr)\b\.?')

def extract_user_info(text):
    info = {}

    # automatic detection and classification of named entities
    header_text = nlp(text[:1800])
    for ent in header_text.ents:
        if ent.label_ == "PERSON" and "name" not in info:
            info["name"] = ent.text.strip()
        #spaCy, GPE (Geopolitical Entity)
        # Named Entity Recognition (NER) label for Non-GPE (Geopolitical Entity) locations, such as mountains, bodies of water, and region
        elif ent.label_ in ("GPE", "LOC") and "location" not in info: # testing
            info["location"] = ent.text.strip()

    # re capturing groups
    search_regex = email_pattern.search(text)
    if search_regex:
        info["email"] = search_regex.group()

    search_regex = phone_pattern.search(text)
    if search_regex:
        info["phone"] = search_regex.group()

    search_regex = links_pattern.search(text)
    if search_regex:
        info["url"] = search_regex.group()

    search_regex = addresses_pattern.search(text)
    if search_regex: # backup address
        info["address"] = search_regex.group()

    return info
#==========================================================================================================================================




# ------------ PARSE AND BUILD HEADER SECTIONS ------------
#==========================================================================================================================================
def extract_skills(skill_section):
    skill_section = "\n".join(skill_section)

    skill_text = nlp(skill_section)
    skills = [chunk.text for chunk in skill_text.noun_chunks]

    return skills

# Check known headers
# Check for unknown headers by semantic similarity
def parse_sections(text, headers):
    with open(headers, 'r') as file:
        headers = load(file)

    # Create a lookup dictionary for headers
    lookup = {}
    for category, variations in headers.items():
        for header in variations:
            lookup[header] = category

    #print(lookup.keys())
    #print(lookup.values())

    # Calculate embeddings by calling model.encode()
    header_embeddings = model.encode(list(lookup.keys()), convert_to_tensor=True)

    sections = {}

    # Add user info into sections
    user_info = extract_user_info(text)
    if user_info:
        sections["user"] = user_info

    current_section = None

    for line in text.splitlines():
        current_line = text_normalizer(line) #normalize text check if is header

        # check if is in header
        if current_line in lookup:
            current_section = lookup[current_line]
            sections[current_section] = []
            continue

        # Check if it could be a header
        elif len(line.split()) < 5 and (line.isupper() or line.istitle()):

            # Calculate embeddings by calling model.encode()
            embeddings = model.encode(line, convert_to_tensor=True)

            # Search header_embeddings for most similar header to embedding
            hits = util.semantic_search(embeddings, header_embeddings, top_k=1)
            # Returns list [0][0] ['score'] ['corpus_id']

            # Get score and which i
            score = hits[0][0]['score']
            header_idx_match = hits[0][0]['corpus_id']

            if score > 0.70:
                current_section = list(lookup.values())[header_idx_match]
                if current_section not in sections:
                    sections[current_section] = []
                continue
            elif score > 0.40:
                #unknown_output.append({"text": line, "confidence": float(score)}) still testing
                current_section = line
                if current_section not in sections:
                    sections[current_section] = []
                continue

        if current_section:
            sections[current_section].append(current_line)

    # Reformat skills in separate strings
    if "skills" in sections.keys() and sections["skills"]:
        sections["skills"] = extract_skills(sections["skills"])

    return sections

#==========================================================================================================================================