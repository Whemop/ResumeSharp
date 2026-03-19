"""
#=============================================================================
#                               main.py
#=============================================================================


Packages Used:
----------------------------------------------------------------------------------


    SpaCy: A open-source library for Natural Language Processing (NLP)
    (https://spacy.io/)

    Re: Regular expression operations
    (https://docs.python.org/3/library/re.html)
    - Used in the text preprocessing stage to clean up the text for any on wanted



    pypdf:

Other useful links:
https://realpython.com/natural-language-processing-spacy-python/

"""

from extract_text import extract_text_from_pdf
from text_preprocess import text_cleaner

from json import load

from sklearn.cluster import KMeans

import spacy
from sentence_transformers import SentenceTransformer

from spacy.matcher import PhraseMatcher

def header_lookup(headers):
    lookup = {}

    for i, j in headers.items():
        for header in j:
            lookup[header] = i

    return lookup

def parse_sections(text, header_lookup):
    sections = {}
    current_section = None

    lines = text.split("\n")
    for line in lines:
        clean_line = line.strip().lower()

        if clean_line in header_lookup:
            current_section = header_lookup[clean_line]
            sections[current_section] = []
            continue

        if current_section:
            sections[current_section].append(line.strip())

    return sections

def finalize_sections(sections):
    for key in sections:
        sections[key] = "\n".join(sections[key])

    return sections

def main():
    # ------------ EXTRACT FILE ------------
    my_resume = "/home/zackary/Downloads/Resume.pdf"
    extracted_text = extract_text_from_pdf(my_resume)

    # ------------ TEXT CLEANING AND PREPROCESSING ------------
    extracted_text = extracted_text.lower()     #convert all text to lower case
    print(extracted_text)


    # need to remove resume styling symbols







    #extracted_text = cleaner.remove_linebreaks(extracted_text)
    #print(extracted_text)

    #extracted_text = cleaner.whitespace_normalization(extracted_text)
    print(extracted_text)

    #print(extracted_text)

    # ------------ SENSITIVE INFORMATION REMOVAL ------------


    # ------------ BUILD HEADER SECTIONS ------------
    with open('header_dictionary.json', 'r') as file:
        header_dictionary = load(file)
    headers = header_lookup(header_dictionary)

    sections = parse_sections(extracted_text, headers)
    sections = finalize_sections(sections)

    nlp = spacy.load("en_core_web_trf")
    skill_text = nlp(sections["skills"])
    skills = [chunk.text.strip() for chunk in skill_text.noun_chunks]

    model = SentenceTransformer("all-MiniLM-L6-v2")  # Transformer model for generating sentence embeddings
    embeddings = model.encode(skills)
    kmeans = KMeans(n_clusters=3).fit_predict(embeddings)

    for skill, label in zip(skills, kmeans):
        print(skill, label)

    cleaner = text_cleaner(sections["experience"])
    experience_text = cleaner.whitespace_normalization(sections["experience"])
    experience_text = nlp(experience_text)

    for sent in experience_text.sents:
        experience = sent.text.strip()
        print(experience)



    for sent in experience_text.sents:
        print(sent.text)


    experience = [chunk.text.strip() for chunk in experience_text.noun_chunks]


    # 1. Load a pretrained Sentence Transformer model






    # ------------ Job Description ------------
    test = nlp("crew trainer at burger king")
    job_description = nlp("We are looking for a highly motivated Senior Vue.js Developer to join our team. You will be responsible for evolving and scaling our existing platforms as well as working on new greenfield projects. Mentoring other developers, practising excellent communication and motivation within the team is essential. There is a lot of scope for responsibility and the individual should be comfortable taking ownership of and managing all aspects of the front-end stack. You will join a team of front-end, back");



    # ------------ Tokenization and Chucking ------------
        #  File Sections (Skills / Experience) and Job Description

    # ------------ Sematic Similarity Comparison ------------
    print(test, "<->", job_description, test.similarity(job_description))

    print("Hello World")

    # ------------ Feedback and Updates ------------


if __name__ == "__main__":
    main()