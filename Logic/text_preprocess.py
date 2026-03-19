import re
import spacy

class spacy_model:
    sm = "en_core_web_sm"
    md = "en_core_web_md"
    lg = "en_core_web_lg"
    trf = "en_core_web_trf"

#==========================================
#
#==========================================
class text_cleaner:
    def __init__(self, text):
        self.text = text

    @staticmethod
    def remove_linebreaks(text):
        linebreaks_pattern = re.sub(r'[\r\n]+', " ", text)
        return linebreaks_pattern

    @staticmethod
    def whitespace_normalization(text):
        whitespace_pattern = re.sub(r"\s+", " ", text)
        return whitespace_pattern

class anonymize_striper:
    def __init__(self, model= spacy_model.sm):
        self.nlp = spacy.load(model)

    @staticmethod
    def remove_emails(text):
        email_pattern = r'\b[A-Za-z0-9._%+-]+\s*@\s*[A-Za-z0-9.-]+\s*(?:\.\s*[A-Za-z]{2,})+\b'
        return re.sub(email_pattern, "", text)

    @staticmethod
    def remove_phones(text):
        phone_pattern = r'\b(?:\+?\d{1,3}[\s.-]?)?(?:\(?\d{3}\)?[\s.-]?)\d{3}[\s.-]?\d{4}\b'
        #phone_pattern = r'\(?\d{3}\)?[-.\s]?-\d{3}[-.\s]?-\d{4}'
        return re.sub(phone_pattern, "x", text)

    @staticmethod
    def remove_links(text):
        links_pattern = r'(https?:\/\/\S+|www\.\S+)'
        return re.sub(links_pattern, "", text)

    @staticmethod
    def remove_addresses(text):
        addresses_pattern = r'\d{1,5}\s+\w+(\s\w+)*\s(?:Street|St|Avenue|Ave|Road|Rd|Boulevard|Blvd|Lane|Ln|Drive|Dr)\b\.?'
        return re.sub(addresses_pattern, "", text)

    def remove_names(self, text):
        doc = self.nlp(text)
        cleaned_text = text

        for ent in reversed(doc.ents):
            if ent.label_ == "PERSON":
                cleaned_text = cleaned_text[:ent.start_char] + "" + cleaned_text[ent.end_char:]
        return cleaned_text

    def anonymize_all(self, text):
        text = self.remove_emails(text)
        text = self.remove_phone(text)
        text = self.remove_addresses(text)
        text = self.remove_names(text)
        return text
