import { useEffect, useState } from "react";

function App() {
  const [books, setBooks] = useState([]);

  useEffect(() => {
    fetch("http://localhost:5117/api/books")
      .then((response) => response.json())
      .then((data) => setBooks(data))
      .catch((error) => console.error(error));
  }, []);

  return (
    <div style={{ padding: "20px" }}>
      <h1>Book Library</h1>

      <h2>Books</h2>

      {books.length === 0 ? (
        <p>Inga böcker hittades.</p>
      ) : (
        <ul>
          {books.map((book) => (
            <li key={book.id}>
              <strong>{book.title}</strong>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

export default App;
