import { render, screen } from '@testing-library/react';
import App from './App';

test('renders learn react link', () => {
  render(<App />);
  const linkElement = screen.getByText(/Mister Ticket/i);
  expect(linkElement).toBeInTheDocument();
});
